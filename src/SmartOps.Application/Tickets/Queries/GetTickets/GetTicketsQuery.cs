using MediatR;
using SmartOps.Application.Tickets.Dtos;

namespace SmartOps.Application.Tickets.Queries.GetTickets;

public record GetTicketsQuery() : IRequest<List<TicketDto>>;