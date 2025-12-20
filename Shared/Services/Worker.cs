using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace De.Amaic.Shared.Services
{
    public class Worker(
        ILogger<Worker> logger,
        IServiceProvider serviceProvider,
        IHostApplicationLifetime appLifetime
    ) : IHostedService
    {
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation(LogMessages.Info.WorkerStarting, DateTimeOffset.Now);

            using var scope = serviceProvider.CreateScope();

            await Tester.RunTest1(serviceProvider, cancellationToken);

            appLifetime.StopApplication();
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation(LogMessages.Info.WorkerStopping, DateTimeOffset.Now);
            return Task.CompletedTask;
        }
    }
}