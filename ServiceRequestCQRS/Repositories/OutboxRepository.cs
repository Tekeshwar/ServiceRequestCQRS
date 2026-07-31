using Microsoft.EntityFrameworkCore;
using ServiceRequestCQRS.Data;
using ServiceRequestCQRS.Entities;

namespace ServiceRequestCQRS.Repositories
{
    public class OutboxRepository : IOutboxRepository
    {
        private readonly ApplicationDbContext _context;

        public OutboxRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(OutboxMessage message)
        {
            _context.OutboxMessages.Add(message);

            return Task.CompletedTask;
        }

        public async Task<List<OutboxMessage>> GetPendingMessagesAsync()
        {
            return await _context.OutboxMessages
                .Where(x => !x.IsProcessed)
                .OrderBy(x => x.OccurredOnUtc)
                .ToListAsync();
        }

        public Task UpdateAsync(OutboxMessage message)
        {
            _context.OutboxMessages.Update(message);

            return Task.CompletedTask;
        }
    }
}
