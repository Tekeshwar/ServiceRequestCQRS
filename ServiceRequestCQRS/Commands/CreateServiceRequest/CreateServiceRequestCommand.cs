using MediatR;

namespace ServiceRequestCQRS.Commands.CreateServiceRequest
{
    public class CreateServiceRequestCommand:IRequest<Guid>
    {
        public string CustomerName { get; set; } = string.Empty;

        public string Issue { get; set; } = string.Empty;
    }
}
