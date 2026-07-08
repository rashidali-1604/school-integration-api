using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SchoolIntegration.Application.Interfaces;

namespace SchoolIntegration.Infrastructure.Events
{
    public class ChannelEventPublisher : IEventPublisher
    {
        private readonly Channel<object> _channel;
        private readonly ILogger<ChannelEventPublisher> _logger;

        public ChannelEventPublisher(Channel<object> channel, ILogger<ChannelEventPublisher> logger)
        {
            _channel = channel;
            _logger = logger;
        }

        public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken) where TEvent : class
        {
            await _channel.Writer.WriteAsync(@event, cancellationToken);
            _logger.LogDebug("Published event of type {EventType}", typeof(TEvent).Name);
        }
    }
}
