using MediatR;

namespace ServiceRequestCQRS.Commands.AssignTechnician
{
    public class AssignTechnicianCommand : IRequest<bool>
    {
        public Guid ServiceRequestId { get; set; }

        public string TechnicianName { get; set; } = string.Empty;
    }
}
