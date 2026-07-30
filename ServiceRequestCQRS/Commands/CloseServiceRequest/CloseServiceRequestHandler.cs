using MediatR;
using ServiceRequestCQRS.Enums;
using ServiceRequestCQRS.Repositories;

namespace ServiceRequestCQRS.Commands.CloseServiceRequest
{
    public class CloseServiceRequestHandler : IRequestHandler<CloseServiceRequestCommand, bool>
    {
        private readonly IServiceRequestRepository _repository;

        public CloseServiceRequestHandler(IServiceRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(CloseServiceRequestCommand request, CancellationToken cancellationToken)
        {
            var serviceRequest = await _repository.GetByIdAsync(request.ServiceRequestId);

            if (serviceRequest == null)
                return false;

            if (serviceRequest.Status != "Assigned")
                throw new Exception(
                    "Only assigned requests can be closed.");

            serviceRequest.Status = ServiceRequestStatus.Closed.ToString(); ;
            serviceRequest.ClosedDate = DateTime.UtcNow;

            await _repository.UpdateAsync(serviceRequest);

            return true;
        }
    }
}
