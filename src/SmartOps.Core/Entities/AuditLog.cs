namespace SmartOps.Core.Entities;

public class AuditLog
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid TicketId { get; private set; }
    public string EventName { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public DateTime OccurredAtUtc { get; private set; } = DateTime.UtcNow;

    private AuditLog() { }

    public static AuditLog Create(Guid ticketId, string eventName, string payload)
        => new()
        {
            TicketId = ticketId,
            EventName = eventName,
            Payload = payload,
            OccurredAtUtc = DateTime.UtcNow
        };
}