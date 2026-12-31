using MediatR;
using SmartOps.Application.Tickets.Dtos;

namespace SmartOps.Application.Tickets.Queries.GetTicketById;

public record GetTicketByIdQuery(Guid Id) : IRequest<TicketDto?>;