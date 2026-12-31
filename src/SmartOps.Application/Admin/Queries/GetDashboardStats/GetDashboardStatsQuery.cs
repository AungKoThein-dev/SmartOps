using MediatR;

namespace SmartOps.Application.Admin.Queries.GetDashboardStats;

public record DashboardStatsDto(
    int Total,
    int New,
    int Assigned,
    int InProgress,
    int Resolved,
    int Closed,
    int Failed);

public record GetDashboardStatsQuery() : IRequest<DashboardStatsDto>;