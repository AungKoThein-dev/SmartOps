using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SmartOps.Core.Entities;
using SmartOps.Infrastructure.Persistence;

namespace SmartOps.Audit.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConnection _connection;
    private readonly IServiceScopeFactory _scopeFactory;
    private IChannel? _channel;

    public Worker(ILogger<Worker> logger, IConnection connection, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _connection = connection;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await _channel.ExchangeDeclareAsync(
            exchange: "smartops.events",
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken);

        var queueName = "audit.ticket-events";
        await _channel.QueueDeclareAsync(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken);

        await _channel.QueueBindAsync(
            queue: queueName,
            exchange: "smartops.events",
            routingKey: "ticket.#",
            cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (_, ea) =>
        {
            var body = Encoding.UTF8.GetString(ea.Body.ToArray());
            _logger.LogInformation("Audit Worker received: {Message}", body);

            try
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
                await db.SaveChangesAsync(stoppingToken);

                _logger.LogInformation("Audit persisted for ticket {TicketId}, event {EventName}", ticketId, eventName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to persist audit log for message: {Message}", body);
            }
            finally
            {
                await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
            }
        };

        await _channel.BasicConsumeAsync(
            queue: queueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_channel is not null)
            await _channel.DisposeAsync();
        await base.StopAsync(cancellationToken);
    }
}