using MediatR;
using SmartOps.Application.Common;
using SmartOps.Application.Common.Interfaces;
using SmartOps.Application.Tickets.Dtos;
using SmartOps.Core.Exceptions;
using SmartOps.Core.Interfaces;

namespace SmartOps.Application.Tickets.Commands.AssignTicket;

public class AssignTicketHandler : IRequestHandler<AssignTicketCommand, TicketDto>
{
    private readonly ITicketRepository _repository;
    private readonly IMessagePublisher _publisher;
    private readonly ICacheService _cache;

    public AssignTicketHandler(ITicketRepository repository, IMessagePublisher publisher, ICacheService cache)
    {
        _repository = repository;
        _publisher = publisher;
        _cache = cache;
    }

    public async Task<TicketDto> Handle(AssignTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = await _repository.GetByIdAsync(request.TicketId, cancellationToken)
            ?? throw new DomainException($"Ticket {request.TicketId} not found.");

        ticket.AssignTo(request.TechnicianId);

        _repository.Update(ticket);
        await _repository.SaveChangesAsync(cancellationToken);

        await _publisher.PublishAsync(
            new { TicketId = ticket.Id, TechnicianId = request.TechnicianId, Event = "TicketAssigned" },
            routingKey: "ticket.assigned",
            cancellationToken);

        await _cache.RemoveAsync(CacheKeys.TicketsAll, cancellationToken);
        await _cache.RemoveAsync(CacheKeys.DashboardStats, cancellationToken);

        return TicketDto.FromEntity(ticket);
    }
}