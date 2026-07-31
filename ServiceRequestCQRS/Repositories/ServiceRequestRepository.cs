using Microsoft.EntityFrameworkCore;
using ServiceRequestCQRS.Data;
using ServiceRequestCQRS.Entities;

namespace ServiceRequestCQRS.Repositories
{
    public class ServiceRequestRepository : IServiceRequestRepository
    {
        private readonly ApplicationDbContext _context;
        public ServiceRequestRepository( ApplicationDbContext context) 
        {
            _context = context;
        }
        public Task AddAsync(ServiceRequest request)
        {
            _context.ServiceRequests.Add(request);
            return Task.CompletedTask;
        }
        public async Task<ServiceRequest?> GetByIdAsync(Guid id)
        {
            return await _context.ServiceRequests
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<ServiceRequest>> GetAllAsync()
        {
            return await _context.ServiceRequests.ToListAsync();
        }

        public  Task UpdateAsync(ServiceRequest request)
        {
            _context.ServiceRequests.Update(request);
            return Task.CompletedTask;
        }
    }
}
