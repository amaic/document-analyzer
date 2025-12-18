using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace De.Amaic.Shared.Services
{
    public class Worker(
        ILogger<Worker> logger,
        IServiceProvider serviceProvider
    ) : IHostedService
    {
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Worker starting at: {time}", DateTimeOffset.Now);

            using var scope = serviceProvider.CreateScope();

            // var myService = scope.ServiceProvider.GetRequiredService<MyService>();
            // await myService.RunAsync(cancellationToken);
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Worker stopping at: {time}", DateTimeOffset.Now);
            return Task.CompletedTask;
        }
    }
}