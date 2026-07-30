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

        public async Task AddAsync(ServiceRequestSummary summary)
        {
            _context.ServiceRequestSummaries.Add(summary);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ServiceRequestSummary summary)
        {
            _context.ServiceRequestSummaries.Update(summary);
            await _context.SaveChangesAsync();
        }

        public async Task<ServiceRequestSummary?> GetByServiceRequestIdAsync(int serviceRequestId)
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
