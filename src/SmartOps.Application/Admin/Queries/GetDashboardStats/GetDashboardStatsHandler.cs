using MediatR;
using SmartOps.Application.Common.Interfaces;
using SmartOps.Core.Enums;
using SmartOps.Core.Interfaces;

namespace SmartOps.Application.Admin.Queries.GetDashboardStats;

public class GetDashboardStatsHandler : IRequestHandler<GetDashboardStatsQuery, DashboardStatsDto>
{
    private const string CacheKey = "smartops:stats:dashboard";
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(15);

    private readonly ITicketRepository _repository;
    private readonly ICacheService _cache;

    public GetDashboardStatsHandler(ITicketRepository repository, ICacheService cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public async Task<DashboardStatsDto> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        var cached = await _cache.GetAsync<DashboardStatsDto>(CacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var tickets = await _repository.GetAllAsync(cancellationToken);

        var stats = new DashboardStatsDto(
            Total: tickets.Count,
            New: tickets.Count(t => t.Status == TicketStatus.New),
            Assigned: tickets.Count(t => t.Status == TicketStatus.Assigned),
            InProgress: tickets.Count(t => t.Status == TicketStatus.InProgress),
            Resolved: tickets.Count(t => t.Status == TicketStatus.Resolved),
            Closed: tickets.Count(t => t.Status == TicketStatus.Closed),
            Failed: tickets.Count(t => t.Status == TicketStatus.Failed));

        await _cache.SetAsync(CacheKey, stats, CacheTtl, cancellationToken);
        return stats;
    }
}