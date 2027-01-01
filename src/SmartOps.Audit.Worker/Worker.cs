using System.Text;
using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SmartOps.Core.Entities;
using SmartOps.Infrastructure.Persistence;

namespace SmartOps.Audit.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConnection _rabbitConnection;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ServiceBusClient? _serviceBusClient;
    private IChannel? _rabbitChannel;

    public Worker(
        ILogger<Worker> logger,
        IConnection rabbitConnection,
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ServiceBusClient? serviceBusClient = null)
    {
        _logger = logger;
        _rabbitConnection = rabbitConnection;
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _serviceBusClient = serviceBusClient;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var provider = _configuration["Messaging:Provider"] ?? "RabbitMQ";
        if (provider.Equals("AzureServiceBus", StringComparison.OrdinalIgnoreCase))
        {
            await RunServiceBusAsync(stoppingToken);
        }
        else
        {
            await RunRabbitMqAsync(stoppingToken);
        }
    }

    // ---------- RabbitMQ Mode ----------
    private async Task RunRabbitMqAsync(CancellationToken stoppingToken)
    {
        _rabbitChannel = await _rabbitConnection.CreateChannelAsync(cancellationToken: stoppingToken);

        await _rabbitChannel.ExchangeDeclareAsync(
            exchange: "smartops.events",
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken);

        var queueName = "audit.ticket-events";
        await _rabbitChannel.QueueDeclareAsync(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken);

        await _rabbitChannel.QueueBindAsync(
            queue: queueName,
            exchange: "smartops.events",
            routingKey: "ticket.#",
            cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(_rabbitChannel);
        consumer.ReceivedAsync += async (_, ea) =>
        {
            var body = Encoding.UTF8.GetString(ea.Body.ToArray());
            _logger.LogInformation("Audit Worker (RabbitMQ) received: {Message}", body);

            try
            {
                await PersistAuditAsync(body, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to persist audit log for message: {Message}", body);
            }
            finally
            {
                await _rabbitChannel.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
            }
        };

        await _rabbitChannel.BasicConsumeAsync(
            queue: queueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    // ---------- Azure Service Bus Mode ----------
    private async Task RunServiceBusAsync(CancellationToken stoppingToken)
    {
        if (_serviceBusClient is null)
            throw new InvalidOperationException("ServiceBusClient is not configured.");

        await using var processor = _serviceBusClient.CreateProcessor(
            topicName: "smartops-events",
            subscriptionName: "audit-subscription",
            new ServiceBusProcessorOptions
            {
                AutoCompleteMessages = false,
                MaxConcurrentCalls = 1
            });

        processor.ProcessMessageAsync += async args =>
        {
            var body = args.Message.Body.ToString();
            _logger.LogInformation("Audit Worker (ServiceBus) received: {Message}", body);

            try
            {
                await PersistAuditAsync(body, stoppingToken);
                await args.CompleteMessageAsync(args.Message, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to persist audit log for ServiceBus message.");
                await args.AbandonMessageAsync(args.Message, cancellationToken: stoppingToken);
            }
        };

        processor.ProcessErrorAsync += args =>
        {
            _logger.LogError(args.Exception, "ServiceBus processor error in Audit Worker");
            return Task.CompletedTask;
        };

        await processor.StartProcessingAsync(stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    // ---------- Shared Persistence ----------
    private async Task PersistAuditAsync(string body, CancellationToken ct)
    {
        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;

        Guid ticketId = Guid.Empty;
        if (root.TryGetProperty("TicketId", out var ticketIdProp) &&
            Guid.TryParse(ticketIdProp.GetString(), out var parsedId))
        {
            ticketId = parsedId;
        }

        var eventName = root.TryGetProperty("Event", out var evtProp)
            ? evtProp.GetString() ?? "Unknown"
            : "Unknown";

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var audit = AuditLog.Create(ticketId, eventName, body);
        db.AuditLogs.Add(audit);
        await db.SaveChangesAsync(ct);

        _logger.LogInformation("Audit persisted for ticket {TicketId}, event {EventName}", ticketId, eventName);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_rabbitChannel is not null)
            await _rabbitChannel.DisposeAsync();
        await base.StopAsync(cancellationToken);
    }
}