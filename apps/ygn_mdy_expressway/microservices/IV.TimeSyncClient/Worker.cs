using IV.Time;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Timers;

namespace IV.TimeSyncClient {
    internal class Worker : BackgroundService {
        private readonly ILogger<Worker> _logger;
        private readonly AppSettings _settings;

        private System.Timers.Timer? _timeCheckTimer;
        private System.Timers.Timer? _timeZoneCheckTimer;

        public Worker(ILogger<Worker> logger, AppSettings settings) {
            _logger = logger;
            _settings = settings;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken) {
            //while (!stoppingToken.IsCancellationRequested) {
            //    // Your background task code here
            //    await Task.Delay(1000, stoppingToken);
            //}
        }

        public override async Task StartAsync(CancellationToken cancellationToken) {

            _logger.Log(LogLevel.Information, "Service Start");


            _timeCheckTimer = new System.Timers.Timer {
                Interval = _settings.TimeSyncIntervalMin * 60 * 1000 // Convert minutes to milliseconds
            };
            _timeCheckTimer.Elapsed += OnTimeCheckElapsed;
            _timeCheckTimer.Start();

            SyncTime();

            await base.StartAsync(cancellationToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken) {

            _timeCheckTimer?.Stop();
            _timeZoneCheckTimer?.Stop();

            //Console.WriteLine("Service Stop");
            _logger.Log(LogLevel.Information, "Service Stop");

            await base.StopAsync(cancellationToken);
        }

        public override void Dispose() {
            base.Dispose();
        }

        private void SyncTime() {
            var time = NPTClient.CheckAndSyncWithServerTime(_settings.TimeSyncServer);
            _logger.Log(LogLevel.Information, $"Sync Time : {time}");
        }

        private void OnTimeCheckElapsed(object? sender, ElapsedEventArgs e) {
            SyncTime();
        }

        private void OnTimeZoneCheckElapsed(object? sender, ElapsedEventArgs e) {
            NPTClient.CheckAndSyncTimeZone();
        }
    }
}
