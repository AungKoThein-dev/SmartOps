using MediatR;
using SmartOps.Application.Tickets.Dtos;

namespace SmartOps.Application.Tickets.Commands.AssignTicket;

public record AssignTicketCommand(Guid TicketId, Guid TechnicianId) : IRequest<TicketDto>;