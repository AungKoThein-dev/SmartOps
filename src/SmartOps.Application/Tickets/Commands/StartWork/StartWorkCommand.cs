using MediatR;
using SmartOps.Application.Tickets.Dtos;

namespace SmartOps.Application.Tickets.Commands.StartWork;

public record StartWorkCommand(Guid TicketId) : IRequest<TicketDto>;