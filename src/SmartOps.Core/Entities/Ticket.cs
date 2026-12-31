namespace SmartOps.Core.Entities;

using SmartOps.Core.Enums;
using SmartOps.Core.Exceptions;

public class Ticket
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public TicketStatus Status { get; private set; } = TicketStatus.New;
    public Guid? AssignedTechnicianId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; private set; } = DateTime.UtcNow;
    public string? FailureReason { get; private set; }
    public string Priority { get; private set; } = "Medium";
    public string Category { get; private set; } = "Operations";
    private Ticket() { }

    public static Ticket Create(string title, string description, string priority = "Medium", string category = "Operations")
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required.");

        return new Ticket
        {
            Title = title,
            Description = description,
            Priority = string.IsNullOrWhiteSpace(priority) ? "Medium" : priority,
            Category = string.IsNullOrWhiteSpace(category) ? "Operations" : category
        };
    }

    public void AssignTo(Guid technicianId)
    {
        if (Status != TicketStatus.New)
            throw new DomainException($"Cannot assign ticket in status {Status}.");

        AssignedTechnicianId = technicianId;
        Status = TicketStatus.Assigned;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void StartWork()
    {
        if (Status != TicketStatus.Assigned)
            throw new DomainException($"Cannot start work in status {Status}.");

        Status = TicketStatus.InProgress;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Resolve()
    {
        if (Status != TicketStatus.InProgress)
            throw new DomainException($"Cannot resolve ticket in status {Status}.");

        Status = TicketStatus.Resolved;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Close()
    {
        if (Status != TicketStatus.Resolved)
            throw new DomainException($"Cannot close ticket in status {Status}.");

        Status = TicketStatus.Closed;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Fail(string reason)
    {
        if (Status == TicketStatus.Closed)
            throw new DomainException("Cannot fail a closed ticket.");

        Status = TicketStatus.Failed;
        FailureReason = reason;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Retry()
    {
        if (Status != TicketStatus.Failed)
            throw new DomainException($"Cannot retry ticket in status {Status}.");

        Status = AssignedTechnicianId.HasValue ? TicketStatus.Assigned : TicketStatus.New;
        FailureReason = null;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}