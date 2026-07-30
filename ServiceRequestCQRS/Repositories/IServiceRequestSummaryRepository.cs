using ServiceRequestCQRS.Entities;

namespace ServiceRequestCQRS.Repositories
{
    public interface IServiceRequestSummaryRepository
    {
        Task AddAsync(ServiceRequestSummary summary);

        Task UpdateAsync(ServiceRequestSummary summary);

        Task<ServiceRequestSummary?> GetByServiceRequestIdAsync(int serviceRequestId);

        Task<List<ServiceRequestSummary>> GetAllAsync();
    }
}
