using System.Threading.Tasks;

namespace ServiceRequestCQRS.Publishers
{
    public interface IEventPublisher
    {
        Task PublishAsync(
        string eventType,
        string payload,
        CancellationToken cancellationToken = default);
    }
}
