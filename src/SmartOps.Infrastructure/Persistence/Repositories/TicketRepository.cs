using Microsoft.EntityFrameworkCore;
using SmartOps.Core.Entities;
using SmartOps.Core.Interfaces;

namespace SmartOps.Infrastructure.Persistence.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _db;

    public TicketRepository(AppDbContext db) => _db = db;

    public Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        _db.Tickets.Add(ticket);
        return Task.CompletedTask;
    }

    public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Tickets.FindAsync(new object[] { id }, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);

    public void Update(Ticket ticket)
    {
        _db.Tickets.Update(ticket);
    }

    public async Task<List<Ticket>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _db.Tickets.AsNoTracking().OrderByDescending(t => t.CreatedAtUtc).ToListAsync(cancellationToken);
}