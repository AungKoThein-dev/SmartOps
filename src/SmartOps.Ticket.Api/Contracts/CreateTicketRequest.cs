namespace SmartOps.Ticket.Api.Contracts;

public record CreateTicketRequest(string Title, string Description, string? Priority = "Medium", string? Category = "Operations");