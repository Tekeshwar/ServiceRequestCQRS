using Microsoft.EntityFrameworkCore;
using ServiceRequestCQRS.Entities;

namespace ServiceRequestCQRS.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {
        }
        public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
        public DbSet<ServiceRequestSummary> ServiceRequestSummaries    => Set<ServiceRequestSummary>();
        public DbSet<OutboxMessage> OutboxMessages    => Set<OutboxMessage>();
    }
}
