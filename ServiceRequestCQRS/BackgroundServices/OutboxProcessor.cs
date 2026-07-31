using ServiceRequestCQRS.Publishers;
using ServiceRequestCQRS.Repositories;
using ServiceRequestCQRS.UnitOfWork;

namespace ServiceRequestCQRS.BackgroundServices
{
    public class OutboxProcessor : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<OutboxProcessor> _logger;

        public OutboxProcessor(IServiceScopeFactory scopeFactory, ILogger<OutboxProcessor> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Outbox Processor Started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();

                var repository =
                    scope.ServiceProvider.GetRequiredService<IOutboxRepository>();

                var publisher =
                    scope.ServiceProvider.GetRequiredService<IEventPublisher>();

                var unitOfWork =
                    scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                var messages =
                    await repository.GetPendingMessagesAsync();

                foreach (var message in messages)
                {
                    try
                    {
                        await publisher.PublishAsync(
                            message.EventType,
                            message.Payload,
                            stoppingToken);

                        message.IsProcessed = true;
                        message.ProcessedOnUtc = DateTime.UtcNow;

                        await repository.UpdateAsync(message);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "Failed to publish event {EventType}",
                            message.EventType);
                    }
                }

                await unitOfWork.SaveChangesAsync(stoppingToken);

                await Task.Delay(
                    TimeSpan.FromSeconds(5),
                    stoppingToken);
            }
        }
    }
}
