using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;
using SmartOps.Application.Common.Interfaces;

namespace SmartOps.Infrastructure.Messaging;

public class AzureServiceBusPublisher : IMessagePublisher, IAsyncDisposable
{
    private readonly ServiceBusClient _client;
    private readonly ServiceBusSender _sender;
    private readonly ILogger<AzureServiceBusPublisher> _logger;

    public AzureServiceBusPublisher(ServiceBusClient client, ILogger<AzureServiceBusPublisher> logger)
    {
        _client = client;
        _logger = logger;
        _sender = _client.CreateSender("smartops-events");
    }

    public async Task PublishAsync<T>(T message, string routingKey, CancellationToken cancellationToken = default) where T : class
    {
        var json = JsonSerializer.Serialize(message);
        var sbMessage = new ServiceBusMessage(json)
        {
            ContentType = "application/json",
            Subject = routingKey // maps RabbitMQ routing key into Service Bus Subject / filter
        };

        await _sender.SendMessageAsync(sbMessage, cancellationToken);
        _logger.LogInformation("Published Azure Service Bus message with subject {RoutingKey}", routingKey);
    }

    public async ValueTask DisposeAsync()
    {
        await _sender.DisposeAsync();
        await _client.DisposeAsync();
    }
}