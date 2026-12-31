using SmartOps.Core.Entities;

namespace SmartOps.Core.Interfaces;

public interface ITicketRepository
{
    Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default);
    Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Ticket>> GetAllAsync(CancellationToken cancellationToken = default);
    void Update(Ticket ticket);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}