using MediatR;
using SmartOps.Application.Common;
using SmartOps.Application.Common.Interfaces;
using SmartOps.Application.Tickets.Dtos;
using SmartOps.Core.Entities;
using SmartOps.Core.Interfaces;

namespace SmartOps.Application.Tickets.Commands.CreateTicket;

public class CreateTicketHandler : IRequestHandler<CreateTicketCommand, TicketDto>
{
    private readonly ITicketRepository _repository;
    private readonly IMessagePublisher _publisher;
    private readonly ICacheService _cache;

    public CreateTicketHandler(ITicketRepository repository, IMessagePublisher publisher, ICacheService cache)
    {
        _repository = repository;
        _publisher = publisher;
        _cache = cache;
    }

    public async Task<TicketDto> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        CreateTicketValidator.Validate(request);

        var ticket = Ticket.Create(request.Title, request.Description, request.Priority, request.Category);

        await _repository.AddAsync(ticket, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        await _publisher.PublishAsync(
            new { TicketId = ticket.Id, Event = "TicketCreated" },
            routingKey: "ticket.created",
            cancellationToken);

        await _cache.RemoveAsync(CacheKeys.TicketsAll, cancellationToken);
        await _cache.RemoveAsync(CacheKeys.DashboardStats, cancellationToken);

        return TicketDto.FromEntity(ticket);
    }
}