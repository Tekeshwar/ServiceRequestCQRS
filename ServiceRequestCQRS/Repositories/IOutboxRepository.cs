using ServiceRequestCQRS.Entities;

namespace ServiceRequestCQRS.Repositories
{
    public interface IOutboxRepository
    {
        Task AddAsync(OutboxMessage message);

        Task<List<OutboxMessage>> GetPendingMessagesAsync();

        Task UpdateAsync(OutboxMessage message);
    }
}
