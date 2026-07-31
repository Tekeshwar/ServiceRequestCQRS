using MediatR;
using ServiceRequestCQRS.Enums;
using ServiceRequestCQRS.Extensions;
using ServiceRequestCQRS.Repositories;
using ServiceRequestCQRS.UnitOfWork;

namespace ServiceRequestCQRS.Commands.AssignTechnician
{
    public class AssignTechnicianHandler : IRequestHandler<AssignTechnicianCommand, bool>
    {
        private readonly IServiceRequestRepository _serviceRequestRepository;
        //private readonly IServiceRequestSummaryRepository _summaryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AssignTechnicianHandler(
            IServiceRequestRepository serviceRequestRepository,
            IServiceRequestSummaryRepository summaryRepository,
            IUnitOfWork unitOfWork)
        {
            _serviceRequestRepository = serviceRequestRepository;
            //_summaryRepository = summaryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(AssignTechnicianCommand request, CancellationToken cancellationToken)
        {
            var serviceRequest =
                await _serviceRequestRepository.GetByIdAsync(request.ServiceRequestId);

            if (serviceRequest == null)
                return false;

            if (serviceRequest.Status != ServiceRequestStatus.Open.Value())
                throw new Exception("Only open requests can be assigned.");

            serviceRequest.Status = ServiceRequestStatus.Assigned.Value();
            serviceRequest.TechnicianName = request.TechnicianName;
            serviceRequest.AssignedDate = DateTime.UtcNow;

            await _serviceRequestRepository.UpdateAsync(serviceRequest);

            // Update Read Model
            //var summary =
            //    await _summaryRepository.GetByServiceRequestIdAsync(serviceRequest.Id);

            //if (summary != null)
            //{
            //    summary.Status = serviceRequest.Status;
            //    summary.TechnicianName = serviceRequest.TechnicianName;

            //    await _summaryRepository.UpdateAsync(summary);
            //}

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
