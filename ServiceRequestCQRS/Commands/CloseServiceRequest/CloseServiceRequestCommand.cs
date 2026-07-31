using MediatR;

namespace ServiceRequestCQRS.Commands.CloseServiceRequest
{
    public class CloseServiceRequestCommand : IRequest<bool>
    {
        public Guid ServiceRequestId { get; set; }
    }
}
