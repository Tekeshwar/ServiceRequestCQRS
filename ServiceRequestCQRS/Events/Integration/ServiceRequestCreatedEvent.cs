namespace ServiceRequestCQRS.Events.Integration
{
    public class ServiceRequestCreatedEvent
    {
        public Guid ServiceRequestId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string Issue { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }
}
