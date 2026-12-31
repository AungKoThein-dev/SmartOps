using MediatR;
using SmartOps.Application.Tickets.Dtos;

namespace SmartOps.Application.Tickets.Commands.CreateTicket;

public record CreateTicketCommand(string Title, string Description, string Priority = "Medium", string Category = "Operations") : IRequest<TicketDto>;