using MediatR;

namespace ServiceRequestCQRS.Commands.CloseServiceRequest
{
    public class CloseServiceRequestCommand : IRequest<bool>
    {
        public int ServiceRequestId { get; set; }
    }
}
