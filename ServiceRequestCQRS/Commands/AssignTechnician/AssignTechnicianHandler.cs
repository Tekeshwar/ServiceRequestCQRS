using MediatR;
using ServiceRequestCQRS.Enums;
using ServiceRequestCQRS.Repositories;

namespace ServiceRequestCQRS.Commands.AssignTechnician
{
    public class AssignTechnicianHandler : IRequestHandler<AssignTechnicianCommand, bool>
    {
        private readonly IServiceRequestRepository _repository;

        public AssignTechnicianHandler(IServiceRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(
            AssignTechnicianCommand request,
            CancellationToken cancellationToken)
        {
            var serviceRequest = await _repository.GetByIdAsync(request.ServiceRequestId);

            if (serviceRequest == null)
                return false;

            serviceRequest.TechnicianName = request.TechnicianName;
            serviceRequest.AssignedDate = DateTime.UtcNow;           
            serviceRequest.Status = ServiceRequestStatus.Assigned.ToString();

            await _repository.UpdateAsync(serviceRequest);

            return true;
        }
    }
}
