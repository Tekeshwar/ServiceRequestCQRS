using ServiceRequestCQRS.Entities;

namespace ServiceRequestCQRS.Repositories
{
    public interface IServiceRequestRepository
    {
        Task AddAsync(ServiceRequest request);

        Task<ServiceRequest?> GetByIdAsync(Guid id);

        Task<List<ServiceRequest>> GetAllAsync();

        Task UpdateAsync(ServiceRequest request);
    }
}
