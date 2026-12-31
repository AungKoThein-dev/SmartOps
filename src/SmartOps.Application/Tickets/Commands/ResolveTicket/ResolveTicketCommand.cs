using MediatR;
using SmartOps.Application.Tickets.Dtos;

namespace SmartOps.Application.Tickets.Commands.ResolveTicket;

public record ResolveTicketCommand(Guid TicketId) : IRequest<TicketDto>;