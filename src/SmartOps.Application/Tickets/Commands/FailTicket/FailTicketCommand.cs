using MediatR;
using SmartOps.Application.Tickets.Dtos;

namespace SmartOps.Application.Tickets.Commands.FailTicket;

public record FailTicketCommand(Guid TicketId, string Reason) : IRequest<TicketDto>;