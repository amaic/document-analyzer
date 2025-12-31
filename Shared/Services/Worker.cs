using De.Amaic.Shared.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace De.Amaic.Shared.Services
{
    public class Worker(
        ILogger<Worker> logger,
        IDocumentAnalyzer documentAnalyzer
    ) : IHostedService
    {
        private CancellationTokenSource? documentAnalyzerTaskSignal = null;
        

        public Task StartAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation(LogMessages.Info.WorkerStarting, DateTimeOffset.Now);

            documentAnalyzerTaskSignal?.Cancel();
            documentAnalyzerTaskSignal = new CancellationTokenSource();

            documentAnalyzer.AnalyzeDocuments_V2(documentAnalyzerTaskSignal.Token);

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation(LogMessages.Info.WorkerStopping, DateTimeOffset.Now);

            documentAnalyzerTaskSignal?.Cancel();
            documentAnalyzerTaskSignal = null;

            return Task.CompletedTask;
        }
    }
}