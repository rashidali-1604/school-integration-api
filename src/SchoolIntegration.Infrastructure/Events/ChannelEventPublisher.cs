using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using SchoolIntegration.Application.Abstractions;

namespace SchoolIntegration.Infrastructure.Events;

internal sealed class ChannelEventPublisher(Channel<object> channel, ILogger<ChannelEventPublisher> logger) : IEventPublisher
{
    public async Task PublishAsync<TEvent>(TEvent @event) where TEvent : notnull
    {
        await channel.Writer.WriteAsync(@event);
        logger.LogDebug("Published event of type {EventType}", typeof(TEvent).Name);
    }
}
