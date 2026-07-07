using SchoolIntegration.Application.Abstractions;

namespace SchoolIntegration.Tests.Fakes;

internal sealed class RecordingEventPublisher : IEventPublisher
{
    public List<object> Published { get; } = new();

    public Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken)
        where TEvent : notnull
    {
        Published.Add(@event);
        return Task.CompletedTask;
    }
}
