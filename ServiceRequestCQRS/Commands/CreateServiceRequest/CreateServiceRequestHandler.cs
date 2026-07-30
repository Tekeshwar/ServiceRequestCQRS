using MediatR;
using ServiceRequestCQRS.Entities;
using ServiceRequestCQRS.Enums;
using ServiceRequestCQRS.Extensions;
using ServiceRequestCQRS.Repositories;

namespace ServiceRequestCQRS.Commands.CreateServiceRequest
{
    public class CreateServiceRequestHandler : IRequestHandler<CreateServiceRequestCommand, int>
    {
        private readonly IServiceRequestRepository _repository;
        private readonly IServiceRequestSummaryRepository _summaryRepository;
        public CreateServiceRequestHandler( IServiceRequestRepository repository, IServiceRequestSummaryRepository summaryRepository) 
        { 
            _repository = repository;
            _summaryRepository = summaryRepository;
        }
        public async Task<int> Handle(CreateServiceRequestCommand request, CancellationToken cancellationToken)
        {
            var entity = new ServiceRequest
            {
                CustomerName = request.CustomerName,
                Issue = request.Issue,
                CreatedDate = DateTime.UtcNow,
                Status = ServiceRequestStatus.Open.Value()

            };
            // Save Write Model
            await _repository.AddAsync(entity);

            // Create Read Model
            var summary = new ServiceRequestSummary
            {
                ServiceRequestId = entity.Id,
                CustomerName = entity.CustomerName,
                Issue = entity.Issue,
                Status = entity.Status,
                TechnicianName = null
            };

            // Save Read Model
            await _summaryRepository.AddAsync(summary);

            return entity.Id;
        }
    }
}
