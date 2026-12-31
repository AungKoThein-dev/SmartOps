using MediatR;
using SmartOps.Application.Common;
using SmartOps.Application.Common.Interfaces;
using SmartOps.Application.Tickets.Dtos;
using SmartOps.Core.Exceptions;
using SmartOps.Core.Interfaces;

namespace SmartOps.Application.Tickets.Commands.FailTicket;

public class FailTicketHandler : IRequestHandler<FailTicketCommand, TicketDto>
{
    private readonly ITicketRepository _repository;
    private readonly IMessagePublisher _publisher;

    private readonly ICacheService _cache;

    public FailTicketHandler(ITicketRepository repository, IMessagePublisher publisher, ICacheService cache)
    {
        _repository = repository;
        _publisher = publisher;
        _cache = cache;
    }

    public async Task<TicketDto> Handle(FailTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = await _repository.GetByIdAsync(request.TicketId, cancellationToken)
            ?? throw new DomainException($"Ticket {request.TicketId} not found.");

        ticket.Fail(request.Reason);

        _repository.Update(ticket);
        await _repository.SaveChangesAsync(cancellationToken);

        await _publisher.PublishAsync(
            new { TicketId = ticket.Id, Reason = request.Reason, Event = "TicketFailed" },
            routingKey: "ticket.failed",
            cancellationToken);

        await _cache.RemoveAsync(CacheKeys.TicketsAll, cancellationToken);
        await _cache.RemoveAsync(CacheKeys.DashboardStats, cancellationToken);

        return TicketDto.FromEntity(ticket);
    }
}