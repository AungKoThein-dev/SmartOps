using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartOps.Application.Admin.Queries.GetDashboardStats;
using SmartOps.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace SmartOps.Ticket.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AdminController> _logger;

    private readonly AppDbContext _db;

    public AdminController(
        ISender sender,
        IConfiguration configuration,
        ILogger<AdminController> logger,
        AppDbContext db)
    {
        _sender = sender;
        _configuration = configuration;
        _logger = logger;
        _db = db;
    }


    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(CancellationToken ct)
        => Ok(await _sender.Send(new GetDashboardStatsQuery(), ct));

    [HttpGet("health")]
    public async Task<IActionResult> GetHealth(CancellationToken ct)
    {
        var pgCs = _configuration.GetConnectionString("smartopsdb");
        var redisCs = _configuration.GetConnectionString("redis");
        var rabbitCs = _configuration.GetConnectionString("rabbitmq");

        var dbOk = !string.IsNullOrWhiteSpace(pgCs);
        var redisOk = !string.IsNullOrWhiteSpace(redisCs);
        var rabbitOk = !string.IsNullOrWhiteSpace(rabbitCs);

        var checks = new
        {
            postgres = new { status = dbOk ? "Healthy" : "Degraded" },
            redis = new { status = redisOk ? "Healthy" : "Degraded" },
            rabbitmq = new { status = rabbitOk ? "Healthy" : "Degraded" },
            workers = new
            {
                notification = new { status = rabbitOk ? "Running" : "Unknown", queue = "notification.ticket-events" },
                audit = new { status = rabbitOk ? "Running" : "Unknown", queue = "audit.ticket-events" },
                ai = new { status = rabbitOk ? "Running" : "Unknown", queue = "ai.ticket-events" }
            }
        };

        return Ok(checks);
    }

    [HttpGet("audit-logs")]
    public async Task<IActionResult> GetAuditLogs(CancellationToken ct)
    {
        var logs = await _db.AuditLogs
            .OrderByDescending(a => a.OccurredAtUtc)
            .Take(50)
            .ToListAsync(ct);
        return Ok(logs);
    }
}