using MediatR;

namespace ServiceRequestCQRS.Commands.CancelServiceRequest
{
    public class CancelServiceRequestCommand : IRequest<bool>
    {
        public int ServiceRequestId { get; set; }

        public string Reason { get; set; } = string.Empty;
    }
}
