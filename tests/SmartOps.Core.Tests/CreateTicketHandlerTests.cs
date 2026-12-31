using SmartOps.Application.Common.Interfaces;
using SmartOps.Application.Tickets.Commands.CreateTicket;
using SmartOps.Core.Entities;
using SmartOps.Core.Enums;
using SmartOps.Core.Exceptions;
using SmartOps.Core.Interfaces;
using Xunit;

namespace SmartOps.Core.Tests
{
    public class CreateTicketHandlerTests
    {
        private sealed class FakeCacheService : ICacheService
        {
            public Task<T?> GetAsync<T>(string key, CancellationToken ct = default) where T : class
                => Task.FromResult<T?>(null);

            public Task SetAsync<T>(string key, T value, TimeSpan expiration, CancellationToken ct = default) where T : class
                => Task.CompletedTask;

            public Task RemoveAsync(string key, CancellationToken ct = default)
                => Task.CompletedTask;

            public Task RemoveByPrefixAsync(string prefix, CancellationToken ct = default)
                => Task.CompletedTask;
        }

        private sealed class FakeTicketRepository : ITicketRepository
        {
            public List<Ticket> Items { get; } = new();

            public Task AddAsync(Ticket ticket, CancellationToken ct = default)
            {
                Items.Add(ticket);
                return Task.CompletedTask;
            }

            public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken ct = default)
                => Task.FromResult(Items.FirstOrDefault(t => t.Id == id));

            public Task<List<Ticket>> GetAllAsync(CancellationToken ct = default)
                => Task.FromResult(Items.ToList());

            public void Update(Ticket ticket)
            {
                var index = Items.FindIndex(t => t.Id == ticket.Id);
                if (index >= 0)
                    Items[index] = ticket;
            }

            public Task SaveChangesAsync(CancellationToken ct = default) => Task.CompletedTask;
        }

        private sealed class FakeMessagePublisher : IMessagePublisher
        {
            public List<(string RoutingKey, object Message)> Published { get; } = new();

            public Task PublishAsync<T>(T message, string routingKey, CancellationToken ct = default) where T : class
            {
                Published.Add((routingKey, message));
                return Task.CompletedTask;
            }
        }

        [Fact]
        public async Task Handle_ValidCommand_CreatesTicketAndPublishesEvent()
        {
            var repo = new FakeTicketRepository();
            var publisher = new FakeMessagePublisher();
            var cache = new FakeCacheService();
            var handler = new CreateTicketHandler(repo, publisher, cache);
            var command = new CreateTicketCommand("Printer broken", "3rd floor");

            var dto = await handler.Handle(command, CancellationToken.None);

            Assert.Equal("Printer broken", dto.Title);
            Assert.Equal("New", dto.Status);
            Assert.Single(repo.Items);
            Assert.Equal(TicketStatus.New, repo.Items[0].Status);
            Assert.Single(publisher.Published);
            Assert.Equal("ticket.created", publisher.Published[0].RoutingKey);
        }

        [Fact]
        public async Task Handle_EmptyTitle_ThrowsDomainException()
        {
            var repo = new FakeTicketRepository();
            var publisher = new FakeMessagePublisher();
            var cache = new FakeCacheService();
            var handler = new CreateTicketHandler(repo, publisher, cache);
            var command = new CreateTicketCommand("", "desc");

            await Assert.ThrowsAsync<DomainException>(
                () => handler.Handle(command, CancellationToken.None));
        }
    }
}