using CouchDB.Driver;
using CouchDB.Driver.Options;
using IV.TGMSDataContext;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net.NetworkInformation;
using System.Timers;

namespace IV.NetworkMonitor {
    internal class Worker : BackgroundService {
        private readonly ILogger<Worker> _logger;
        private readonly AppSettings _settings;

        private System.Timers.Timer? _deviceMonitorTimer;

        TollLaneContext _tollLaneContext;
        private List<Device> _devices;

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

            //Console.WriteLine("Service Start");
            _logger.Log(LogLevel.Information, "Service Start");
            try {

                //CouchOptionsBuilder optionsBuilder = new CouchOptionsBuilder<TollLaneContext>()
                //    .UseEndpoint(_settings.DbServerUrl)
                //    .UseBasicAuthentication(_settings.DbUser, _settings.DbPassword)
                //    .EnsureDatabaseExists();

                //var options = optionsBuilder.Options as CouchOptions<TollLaneContext>;

                _tollLaneContext = TollLaneContext.Create(_settings.DbServerUrl, _settings.DbUser, _settings.DbPassword);
                _devices = GetDevicesFromConfig();

                _deviceMonitorTimer = new System.Timers.Timer {
                    Interval = _settings.MonitorIntervalSec * 1000 // Convert seconds to milliseconds
                };
                _deviceMonitorTimer.Elapsed += OnDevicesMonitorElapsed;
                _deviceMonitorTimer.Start();

                PingDevices();
            }
            catch(Exception ex) {
                _logger.LogError(ex.Message);
            }

            await base.StartAsync(cancellationToken);
        }

        public List<Device> GetDevicesFromConfig() {

            var dbDevices = _tollLaneContext.Device.Where(d => d.tollGateCode == _settings.TollGateCode && d.active).ToList();
            return dbDevices;
        }

        public override async Task StopAsync(CancellationToken cancellationToken) {

            _deviceMonitorTimer?.Stop();

            _logger.Log(LogLevel.Information, "Service Stop");

            await base.StopAsync(cancellationToken);
        }

        public override void Dispose() {
            base.Dispose();
        }

        private async void PingDevices() {
            _logger.Log(LogLevel.Information, "Ping Start");

            int aliveCount = 0;
            int deadCount = 0;
            var devices = new List<Device>();
            foreach (var device in _devices) {
                bool isAlive = PingDevice(device.ip);
                //if (isAlive) aliveCount++; else deadCount++;
                (isAlive ? ref aliveCount : ref deadCount)++;
                string newStatus = isAlive ? "Alive" : "Dead";

                _logger.Log(LogLevel.Information, $"Ping {device.ip} : {newStatus}");
                if (device.status != newStatus) {
                    device.status = newStatus;
                    device.statusStartTime = DateTime.Now;
                }
                device.lastChecked = DateTime.Now;
                devices.Add(device);
                
            }

            if(devices.Count > 0) {
                await _tollLaneContext.Device.AddOrUpdateRangeAsync(devices);
            }
        }

        private void OnDevicesMonitorElapsed(object? sender, ElapsedEventArgs e) {
            PingDevices();
        }

        private bool PingDevice(string ip) {
            try {
                Ping ping = new Ping();
                PingReply reply = ping.Send(ip);
                return reply.Status == IPStatus.Success;
            }
            catch {
                return false;
            }
        }
    }
}
