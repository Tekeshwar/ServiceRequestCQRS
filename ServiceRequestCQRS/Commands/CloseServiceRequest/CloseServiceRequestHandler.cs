using MediatR;
using ServiceRequestCQRS.Enums;
using ServiceRequestCQRS.Extensions;
using ServiceRequestCQRS.Repositories;
using ServiceRequestCQRS.UnitOfWork;

namespace ServiceRequestCQRS.Commands.CloseServiceRequest
{
    public class CloseServiceRequestHandler : IRequestHandler<CloseServiceRequestCommand, bool>
    {
        private readonly IServiceRequestRepository _serviceRequestRepository;
        //private readonly IServiceRequestSummaryRepository _summaryRepository;
        private readonly IUnitOfWork _unitOfWork;
        public CloseServiceRequestHandler(
            IServiceRequestRepository serviceRequestRepository, 
            IServiceRequestSummaryRepository summaryRepository,
            IUnitOfWork unitOfWork)
        {
            _serviceRequestRepository = serviceRequestRepository;
            //_summaryRepository = summaryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(CloseServiceRequestCommand request, CancellationToken cancellationToken)
        {
            var serviceRequest =
                await _serviceRequestRepository.GetByIdAsync(request.ServiceRequestId);

            if (serviceRequest == null)
                return false;

            if (serviceRequest.Status != ServiceRequestStatus.Assigned.Value())
                throw new Exception("Only assigned requests can be closed.");

            serviceRequest.Status = ServiceRequestStatus.Closed.Value();
            serviceRequest.ClosedDate = DateTime.UtcNow;

            await _serviceRequestRepository.UpdateAsync(serviceRequest);

            // Update Read Model
            //var summary =
            //    await _summaryRepository.GetByServiceRequestIdAsync(serviceRequest.Id);

            //if (summary != null)
            //{
            //    summary.Status = serviceRequest.Status;

            //    await _summaryRepository.UpdateAsync(summary);
            //    await _unitOfWork.SaveChangesAsync();
            //}

            return true;
        }
    }
}
