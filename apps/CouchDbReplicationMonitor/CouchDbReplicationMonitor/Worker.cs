using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace IV.CouchDbReplicationMonitor {
    public class Worker : BackgroundService {
        private readonly ILogger<Worker> _logger;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        private readonly AppSettings _settings;

        public Worker(ILogger<Worker> logger, IOptions<AppSettings> options) {
            _logger = logger;
            _settings = options.Value;

            //_couchDBSyncHelper = new CouchDBSyncHelper(_settings.CouchDbUri, _settings.CouchDbUserName, _settings.CouchDbPassword, _settings.CouchDBNamePrefix);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken) {
            _logger.LogInformation("Worker started at: {time}", DateTimeOffset.Now);

            while (!stoppingToken.IsCancellationRequested) {
                if (await _semaphore.WaitAsync(0, stoppingToken)) {
                    _logger.LogInformation("Starting task at: {time}", DateTimeOffset.Now);

                    _ = Task.Run(async () =>
                    {
                        try {
                            //await DoDataSyncAsync(primaryKeys, stoppingToken);
                        }
                        catch (Exception ex) {
                            _logger.LogError(ex, "An error occurred while executing the task.");
                        }
                        finally {
                            _semaphore.Release();
                        }
                    }, stoppingToken);
                }
                else {
                    _logger.LogWarning("Previous task is still running. Skipping this iteration at: {time}", DateTimeOffset.Now);
                }

                await Task.Delay(TimeSpan.FromSeconds(_settings.SyncIntervalInSec), stoppingToken);
            }

            _logger.LogInformation("Worker stopping at: {time}", DateTimeOffset.Now);
        }

        private async Task DoDataSyncAsync(Dictionary<string, string> primaryKeys, CancellationToken cancellationToken) {
            _logger.LogInformation("Sync started at: {time}", DateTimeOffset.Now);

           

            _logger.LogInformation("Sync completed at: {time}", DateTimeOffset.Now);
        }

        public override async Task StopAsync(CancellationToken cancellationToken) {
            await base.StopAsync(cancellationToken);
            _logger.Log(LogLevel.Information, "Service Stop");
        }

        public override void Dispose() {
            base.Dispose();
        }
    }

}
