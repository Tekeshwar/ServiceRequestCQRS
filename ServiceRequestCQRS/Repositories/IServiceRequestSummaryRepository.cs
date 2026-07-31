using ServiceRequestCQRS.Entities;

namespace ServiceRequestCQRS.Repositories
{
    public interface IServiceRequestSummaryRepository
    {
        Task AddAsync(ServiceRequestSummary summary);

        Task UpdateAsync(ServiceRequestSummary summary);

        Task<ServiceRequestSummary?> GetByServiceRequestIdAsync(Guid serviceRequestId);

        Task<List<ServiceRequestSummary>> GetAllAsync();
    }
}
