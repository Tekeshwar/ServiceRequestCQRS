using Microsoft.EntityFrameworkCore;
using ServiceRequestCQRS.Data;
using ServiceRequestCQRS.Entities;

namespace ServiceRequestCQRS.Repositories
{
    public class ServiceRequestSummaryRepository : IServiceRequestSummaryRepository
    {
        private readonly ApplicationDbContext _context;

        public ServiceRequestSummaryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public  Task AddAsync(ServiceRequestSummary summary)
        {
            _context.ServiceRequestSummaries.Add(summary);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(ServiceRequestSummary summary)
        {
            _context.ServiceRequestSummaries.Update(summary);
            return Task.CompletedTask;
        }

        public async Task<ServiceRequestSummary?> GetByServiceRequestIdAsync(Guid serviceRequestId)
        {
            return await _context.ServiceRequestSummaries
                .FirstOrDefaultAsync(x => x.ServiceRequestId == serviceRequestId);
        }

        public async Task<List<ServiceRequestSummary>> GetAllAsync()
        {
            return await _context.ServiceRequestSummaries
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
