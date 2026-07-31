namespace ServiceRequestCQRS.Entities
{
    public class ServiceRequestSummary
    {
        public int Id { get; set; }

        public Guid ServiceRequestId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string Issue { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string? TechnicianName { get; set; }
    }
}
