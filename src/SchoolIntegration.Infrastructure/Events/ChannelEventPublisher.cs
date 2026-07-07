using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using SchoolIntegration.Application.Abstractions;

namespace SchoolIntegration.Infrastructure.Events;

internal sealed class ChannelEventPublisher : IEventPublisher
{
    private readonly Channel<object> _channel;
    private readonly ILogger<ChannelEventPublisher> _logger;

    public ChannelEventPublisher(Channel<object> channel, ILogger<ChannelEventPublisher> logger)
    {
        _channel = channel;
        _logger = logger;
    }

    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken)
        where TEvent : notnull
    {
        await _channel.Writer.WriteAsync(@event, cancellationToken);
        _logger.LogDebug("Published event of type {EventType}", typeof(TEvent).Name);
    }
}
