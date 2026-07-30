using MediatR;
using ServiceRequestCQRS.Enums;
using ServiceRequestCQRS.Extensions;
using ServiceRequestCQRS.Repositories;

namespace ServiceRequestCQRS.Commands.CancelServiceRequest
{
    public class CancelServiceRequestHandler
    : IRequestHandler<CancelServiceRequestCommand, bool>
    {
        private readonly IServiceRequestRepository _repository;

        public CancelServiceRequestHandler(IServiceRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(CancelServiceRequestCommand request, CancellationToken cancellationToken)
        {
            var serviceRequest =
                await _repository.GetByIdAsync(request.ServiceRequestId);

            if (serviceRequest == null)
                return false;

            if (serviceRequest.Status != "Open")
                throw new Exception(
                    "Only open requests can be cancelled.");

            serviceRequest.Status = ServiceRequestStatus.Cancelled.Value(); ;
            serviceRequest.CancelReason = request.Reason;

            await _repository.UpdateAsync(serviceRequest);

            return true;
        }
    }
}
