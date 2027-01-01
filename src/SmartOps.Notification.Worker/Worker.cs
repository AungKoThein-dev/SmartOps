using System.Text;
using System.Text.Json;
using Azure.Messaging.ServiceBus;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace SmartOps.Notification.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConnection _rabbitConnection;
    private readonly IConfiguration _configuration;
    private readonly ServiceBusClient? _serviceBusClient;
    private IChannel? _rabbitChannel;

    public Worker(
        ILogger<Worker> logger,
        IConnection rabbitConnection,
        IConfiguration configuration,
        ServiceBusClient? serviceBusClient = null)
    {
        _logger = logger;
        _rabbitConnection = rabbitConnection;
        _configuration = configuration;
        _serviceBusClient = serviceBusClient;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var provider = _configuration["Messaging:Provider"] ?? "RabbitMQ";
        if (provider.Equals("AzureServiceBus", StringComparison.OrdinalIgnoreCase))
            await RunServiceBusAsync(stoppingToken);
        else
            await RunRabbitMqAsync(stoppingToken);
    }

    private async Task RunRabbitMqAsync(CancellationToken stoppingToken)
    {
        _rabbitChannel = await _rabbitConnection.CreateChannelAsync(cancellationToken: stoppingToken);

        await _rabbitChannel.ExchangeDeclareAsync(
            exchange: "smartops.events",
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken);

        var queueName = "notification.ticket-events";
        await _rabbitChannel.QueueDeclareAsync(queueName, durable: true, exclusive: false, autoDelete: false, cancellationToken: stoppingToken);
        await _rabbitChannel.QueueBindAsync(queueName, "smartops.events", "ticket.#", cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(_rabbitChannel);
        consumer.ReceivedAsync += async (_, ea) =>
        {
            var body = Encoding.UTF8.GetString(ea.Body.ToArray());
            HandleNotification(body);
            await _rabbitChannel.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
        };

        await _rabbitChannel.BasicConsumeAsync(queueName, autoAck: false, consumer: consumer, cancellationToken: stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task RunServiceBusAsync(CancellationToken stoppingToken)
    {
        if (_serviceBusClient is null) throw new InvalidOperationException("ServiceBusClient is not configured.");

        await using var processor = _serviceBusClient.CreateProcessor(
            "smartops-events", "notification-subscription",
            new ServiceBusProcessorOptions { AutoCompleteMessages = false });

        processor.ProcessMessageAsync += async args =>
        {
            HandleNotification(args.Message.Body.ToString());
            await args.CompleteMessageAsync(args.Message, stoppingToken);
        };

        processor.ProcessErrorAsync += args =>
        {
            _logger.LogError(args.Exception, "ServiceBus processor error in Notification Worker");
            return Task.CompletedTask;
        };

        await processor.StartProcessingAsync(stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private void HandleNotification(string body)
    {
        var eventName = "Unknown";
        var ticketId = "Unknown";
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("Event", out var evt)) eventName = evt.GetString() ?? "Unknown";
            if (doc.RootElement.TryGetProperty("TicketId", out var id)) ticketId = id.GetString() ?? "Unknown";
        }
        catch { }

        _logger.LogInformation("Simulated notification for event {Event} on ticket {TicketId}", eventName, ticketId);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_rabbitChannel is not null)
            await _rabbitChannel.DisposeAsync();
        await base.StopAsync(cancellationToken);
    }
}