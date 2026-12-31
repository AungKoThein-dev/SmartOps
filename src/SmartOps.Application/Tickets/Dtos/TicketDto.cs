using SmartOps.Core.Entities;

namespace SmartOps.Application.Tickets.Dtos;

public record TicketDto(
    Guid Id,
    string Title,
    string Description,
    string Status,
    string Priority,
    string Category,
    Guid? AssignedTechnicianId,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    string? FailureReason)
{
    public static TicketDto FromEntity(Ticket ticket) => new(
        ticket.Id,
        ticket.Title,
        ticket.Description,
        ticket.Status.ToString(),
        ticket.Priority,
        ticket.Category,
        ticket.AssignedTechnicianId,
        ticket.CreatedAtUtc,
        ticket.UpdatedAtUtc,
        ticket.FailureReason);
}