using MediatR;
using SmartOps.Application.Tickets.Dtos;

namespace SmartOps.Application.Tickets.Commands.RetryTicket;

public record RetryTicketCommand(Guid TicketId) : IRequest<TicketDto>;