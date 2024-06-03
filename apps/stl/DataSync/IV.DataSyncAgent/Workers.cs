using Dotmim.Sync;
using Dotmim.Sync.Enumerations;
using Dotmim.Sync.MariaDB;
using Dotmim.Sync.MySql;
using Dotmim.Sync.Sqlite;
using Dotmim.Sync.SqlServer;
using Dotmim.Sync.Web.Client;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net.NetworkInformation;

namespace IV.DataSyncAgent {
    internal class Worker: BackgroundService {
        private readonly ILogger<Worker> _logger;
        private readonly AppSettings _settings;
        private System.Timers.Timer? _syncTimer;
        private SyncAgent? _syncAgent;
        private int _syncing = 0;
        private readonly DateTime _currentDate = DateTime.Now;

        public Worker(ILogger<Worker> logger, AppSettings settings) {
            _logger = logger;
            _settings = settings;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken) {

        }

        public override async Task StartAsync(CancellationToken cancellationToken) {
            _logger.Log(LogLevel.Information, "Service Start");

            if (string.IsNullOrWhiteSpace(_settings.Tables)) {
                _logger.Log(LogLevel.Information, "No tables to sync");
                return;
            }

            if (string.IsNullOrWhiteSpace(_settings.ServerConnectionString) && string.IsNullOrWhiteSpace(_settings.RemoteOrchestratorUrl)) {
                _logger.Log(LogLevel.Information, "No server to sync");
                return;
            }

            if (string.IsNullOrWhiteSpace(_settings.ClientConnectionString)) {
                _logger.Log(LogLevel.Information, "No client to sync");
                return;
            }

            var options = new SyncOptions();
            options.BatchSize = 1000;

            var remoteOrchestrator = CreateRemoteOrchestrator(options);
            if(remoteOrchestrator == null) {
                return;
            }
            var localOrchestrator = CreateLocalOrchestrator(remoteOrchestrator.Options);
            if(localOrchestrator == null) {
                return;
            }

            var tables = _settings.Tables.Split(",");
            if (tables.Length > 0 && tables.All(t => t.Length > 0)) {              
                _syncAgent = new SyncAgent(localOrchestrator, remoteOrchestrator);
                _syncTimer = new System.Timers.Timer(_settings.SyncInterval * 1000);
                _syncTimer.Elapsed += async (s, e) => {
                    if (0 == Interlocked.Exchange(ref _syncing, 1)) {
                        try {
                            if (PingHost(_settings.ServerAddress)){

                                //ping 
                                DateTime currentDateTime = DateTime.Now;

                                DateTime now = currentDateTime.Date;
                                DateTime todayAtMidnightExplicit = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);

                                _logger.Log(LogLevel.Information, "Sync starts");
                              
                                // Create a SyncSetup object with the tables you want to synchronize
                                var setup = new SyncSetup(tables);
                                
                                //  setup.Tables["Tolls"].SyncDirection = SyncDirection.UploadOnly;
                                setup.Tables["Tolls"].SyncDirection = SyncDirection.UploadOnly;
                               // setup.Tables["Vehicles"].SyncDirection = SyncDirection.UploadOnly;
                                setup.Tables["TollExtraCharges"].SyncDirection = SyncDirection.UploadOnly;

                                //setup.Filters.Add("Tolls", "TollDate");

                                //var parameters = new SyncParameters();
                                //parameters.Add("TollDate", todayAtMidnightExplicit);

                                var result = await _syncAgent.SynchronizeAsync(setup);
                                if (result != null) {
                                    _logger.Log(LogLevel.Information, result.ToString());
                                }
                                _logger.Log(LogLevel.Information, "Sync ends");
                            }

                        }
                        catch (Exception ex) {
                            _logger.Log(LogLevel.Error, ex.ToString());
                        }
                        finally {
                            Interlocked.Exchange(ref _syncing, 0);
                        }
                    }
                };
                _syncTimer.AutoReset = true;
                _syncTimer.Enabled = true;
            }
            else {
                _logger.Log(LogLevel.Information, "Invalid table names");
            }
        }

        public override async Task StopAsync(CancellationToken cancellationToken) {

            await base.StopAsync(cancellationToken);
            _logger.Log(LogLevel.Information, "Service Stop");
        }

        public override void Dispose() {
            base.Dispose();

            if (_syncTimer != null) {
                _syncTimer.Stop();
                _syncTimer.Dispose();
            }

            if(_syncAgent != null) {
                _syncAgent.Dispose();
            }
        }

        private RemoteOrchestrator? CreateRemoteOrchestrator(SyncOptions options) {
            try {
                if (!string.IsNullOrEmpty(_settings.ServerConnectionString)) {
                    var remoteProvider = CreateProvider(_settings.ServerDB, _settings.ServerConnectionString);
                    var remoteOrchestrator = new RemoteOrchestrator(remoteProvider, options);
                    return remoteOrchestrator;
                }
                else {
                    var remoteOrchestrator = new WebRemoteOrchestrator(_settings.RemoteOrchestratorUrl);
                    remoteOrchestrator.HttpClient.Timeout = TimeSpan.FromMinutes(15);
                    return remoteOrchestrator;
                }
            }
            catch (Exception ex) {
                _logger.Log(LogLevel.Error, ex.ToString());
                return null;
            }
        }

        private LocalOrchestrator? CreateLocalOrchestrator(SyncOptions options) {
            try {
                var clientProvider = CreateProvider(_settings.ClientDB, _settings.ClientConnectionString);
                var localOrchestrator = new LocalOrchestrator(clientProvider, options);
                return localOrchestrator;
            }
            catch (Exception ex) {
                _logger.Log(LogLevel.Error, ex.ToString());
                return null;
            }
        }

        private CoreProvider CreateProvider(string db, string connectionString) {

            CoreProvider provider = db switch {
                "MySql" => new MySqlSyncProvider(connectionString),
                "MariaDB" => new MariaDBSyncProvider(connectionString),
                "SQLite" => new SqliteSyncProvider(connectionString),
                "SqlServer" => new SqlSyncProvider(connectionString),
                "SqlServerChangeTracking" => new SqlSyncChangeTrackingProvider(connectionString),
                _ => throw new Exception("Invalid DB"),
            };
            return provider;
        }

        private bool PingHost(string nameOrAddress) {
            bool pingable = false;
            Ping pinger = null;

            try {
                pinger = new Ping();
                PingReply reply = pinger.Send(nameOrAddress);
                _logger.Log(LogLevel.Information, reply.Status.ToString());
                pingable = reply.Status == IPStatus.Success;
            }
            catch (PingException) {
                // Discard PingExceptions and return false;
            }
            finally {
                if (pinger != null) {
                    pinger.Dispose();
                }
            }
            _logger.Log(LogLevel.Information, pingable.ToString());
            return pingable;
        }
    }
}
