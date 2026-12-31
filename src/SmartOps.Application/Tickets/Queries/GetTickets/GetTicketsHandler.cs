using MediatR;
using SmartOps.Application.Common.Interfaces;
using SmartOps.Application.Tickets.Dtos;
using SmartOps.Core.Interfaces;

namespace SmartOps.Application.Tickets.Queries.GetTickets;

public class GetTicketsHandler : IRequestHandler<GetTicketsQuery, List<TicketDto>>
{
    private const string CacheKey = "smartops:tickets:all";
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(30);

    private readonly ITicketRepository _repository;
    private readonly ICacheService _cache;

    public GetTicketsHandler(ITicketRepository repository, ICacheService cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public async Task<List<TicketDto>> Handle(GetTicketsQuery request, CancellationToken cancellationToken)
    {
        var cached = await _cache.GetAsync<List<TicketDto>>(CacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var tickets = await _repository.GetAllAsync(cancellationToken);
        var dtos = tickets.Select(TicketDto.FromEntity).ToList();

        await _cache.SetAsync(CacheKey, dtos, CacheTtl, cancellationToken);
        return dtos;
    }
}