using MediatR;
using ServiceRequestCQRS.Entities;
using ServiceRequestCQRS.Repositories;

namespace ServiceRequestCQRS.Commands.CreateServiceRequest
{
    public class CreateServiceRequestHandler : IRequestHandler<CreateServiceRequestCommand, int>
    {
        private readonly IServiceRequestRepository _repository;
        public CreateServiceRequestHandler( IServiceRequestRepository repository) 
        { 
            _repository = repository;
        }
        public async Task<int> Handle(CreateServiceRequestCommand request, CancellationToken cancellationToken)
        {
            var entity = new ServiceRequest
            {
                CustomerName = request.CustomerName,
                Issue = request.Issue,
                CreatedDate = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);

            return entity.Id;
        }
    }
}
