using SmartOps.Application.Common.Interfaces;

namespace SmartOps.Infrastructure.Messaging;

public class NoopMessagePublisher : IMessagePublisher
{
    public Task PublishAsync<T>(T message, string routingKey, CancellationToken cancellationToken = default) where T : class
    {
        // Placeholder until RabbitMQ / Azure Service Bus is wired.
        return Task.CompletedTask;
    }
}