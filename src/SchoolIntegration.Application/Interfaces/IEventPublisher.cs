using System.Threading;
using System.Threading.Tasks;

namespace SchoolIntegration.Application.Interfaces
{
    public interface IEventPublisher
    {
        Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken) where TEvent : class;
    }
}
