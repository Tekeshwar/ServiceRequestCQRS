namespace ServiceRequestCQRS.Entities
{
    public class ServiceRequest
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string CustomerName { get; set; } = string.Empty;

        public string Issue { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }

        public string Status { get; set; } = "Open";

        public string? TechnicianName { get; set; }

        public DateTime? AssignedDate { get; set; }

        public DateTime? ClosedDate { get; set; }

        public string? CancelReason { get; set; }
    }
}
