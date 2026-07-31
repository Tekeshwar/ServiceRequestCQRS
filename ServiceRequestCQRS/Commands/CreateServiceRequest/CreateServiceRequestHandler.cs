using MediatR;
using ServiceRequestCQRS.Entities;
using ServiceRequestCQRS.Enums;
using ServiceRequestCQRS.Events.Integration;
using ServiceRequestCQRS.Extensions;
using ServiceRequestCQRS.Repositories;
using ServiceRequestCQRS.UnitOfWork;
using System.Text.Json;

namespace ServiceRequestCQRS.Commands.CreateServiceRequest
{
    public class CreateServiceRequestHandler : IRequestHandler<CreateServiceRequestCommand, Guid>
    {
        private readonly IServiceRequestRepository _repository;
        //private readonly IServiceRequestSummaryRepository _summaryRepository;
        private readonly IOutboxRepository _outboxRepository;
        private readonly IUnitOfWork _unitOfWork;
        public CreateServiceRequestHandler( 
            IServiceRequestRepository repository,
            IOutboxRepository outboxRepository,
            IUnitOfWork unitOfWork) 
        { 
            _repository = repository;
            //_summaryRepository = summaryRepository;.
            _outboxRepository = outboxRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Guid> Handle(CreateServiceRequestCommand request, CancellationToken cancellationToken)
        {
            var entity = new ServiceRequest
            {
                Id = Guid.NewGuid(),
                CustomerName = request.CustomerName,
                Issue = request.Issue,
                CreatedDate = DateTime.UtcNow,
                Status = ServiceRequestStatus.Open.Value()

            };
            // Save Write Model
            await _repository.AddAsync(entity);

            // Create Read Model
            //var summary = new ServiceRequestSummary
            //{
            //    ServiceRequestId = entity.Id,
            //    CustomerName = entity.CustomerName,
            //    Issue = entity.Issue,
            //    Status = entity.Status,
            //    TechnicianName = null
            //};

            // Save Read Model
            //await _summaryRepository.AddAsync(summary);

            var integrationEvent = new ServiceRequestCreatedEvent
            {
                ServiceRequestId = entity.Id,
                CustomerName = entity.CustomerName,
                Issue = entity.Issue,
                Status = entity.Status
            };

            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                EventType = nameof(ServiceRequestCreatedEvent),
                Payload = JsonSerializer.Serialize(integrationEvent),
                OccurredOnUtc = DateTime.UtcNow,
                IsProcessed = false
            };

            await _outboxRepository.AddAsync(outboxMessage);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }
    }
}
