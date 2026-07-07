namespace SchoolIntegration.Application.Abstractions;

public interface IEventPublisher
{
    Task PublishAsync<TEvent>(TEvent @event) where TEvent : notnull;
}
