using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SchoolIntegration.Application.IntegrationEvents;

namespace SchoolIntegration.Infrastructure.Events
{
    public class StudentImportCompletedHandler : BackgroundService
    {
        private readonly Channel<object> _channel;
        private readonly ILogger<StudentImportCompletedHandler> _logger;

        public StudentImportCompletedHandler(Channel<object> channel, ILogger<StudentImportCompletedHandler> logger)
        {
            _channel = channel;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var evt in _channel.Reader.ReadAllAsync(stoppingToken))
            {
                if (evt is StudentImportCompleted completed)
                {
                    _logger.LogInformation(
                        "[event] StudentImportCompleted ImportId={ImportId} School={SchoolId} Total={Total} Success={Success} Failed={Failed} Status={Status}",
                        completed.ImportId, completed.SchoolId, completed.Total, completed.Successful, completed.Failed, completed.Status);
                }
                else
                {
                    _logger.LogDebug("[event] Ignoring event of type {EventType}", evt.GetType().Name);
                }
            }
        }
    }
}
