using MediatR;
using SmartOps.Application.Tickets.Dtos;

namespace SmartOps.Application.Tickets.Commands.CloseTicket;

public record CloseTicketCommand(Guid TicketId) : IRequest<TicketDto>;