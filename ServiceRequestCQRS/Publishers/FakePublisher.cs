namespace ServiceRequestCQRS.Publishers
{
    public class FakeEventPublisher : IEventPublisher
    {
        private readonly ILogger<FakeEventPublisher> _logger;

        public FakeEventPublisher(ILogger<FakeEventPublisher> logger)
        {
            _logger = logger;
        }

        public Task PublishAsync(string eventType, string payload, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
                "Publishing Event : {EventType}",
                eventType);

            _logger.LogInformation(
                "Payload : {Payload}",
                payload);

            return Task.CompletedTask;
        }
    }
}
