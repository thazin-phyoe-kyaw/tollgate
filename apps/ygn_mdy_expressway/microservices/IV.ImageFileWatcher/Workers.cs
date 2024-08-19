using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using IV.ImageFileWatcher.Helpers;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Disposables;
using System.Text;
using System.Threading.Tasks;

using IV.Utils;
using IV.FileMover;
using System.Net.NetworkInformation;

namespace IV.ImageFileWatcher {
    internal class Worker : BackgroundService {
        private readonly ILogger<Worker> _logger;
        private readonly AppSettings _settings;
        private FileSystemWatcher _watcher;
        private GraphQLHttpClient _graphQLClient;
        private FileMoverWithFtp _fileMoverWithFtp;

        private readonly CompositeDisposable _disposer = new();
        private ConcurrentQueue<string> _fileQueue = new ConcurrentQueue<string>();
        private System.Timers.Timer _fileMoveTimer;

        public Worker(ILogger<Worker> logger, AppSettings settings) {
            _logger = logger;
            _settings = settings;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken) {

        }

        public override async Task StartAsync(CancellationToken cancellationToken) {
            _logger.Log(LogLevel.Information, "Service Start");
            Console.WriteLine("Service Start");
            Console.WriteLine(_settings.FTPServerIP);
            _fileMoverWithFtp = new FileMoverWithFtp(_settings.ImageBaseDir, _settings.FTPServerIP, "/", _settings.FTPServerUserName, _settings.FTPServerPassword);
        }
        public override async Task StopAsync(CancellationToken cancellationToken) {

            _logger.Log(LogLevel.Information, "Service Stop");
            _disposer.Dispose();
            await base.StopAsync(cancellationToken);
        }
        public override void Dispose() {
            _fileMoverWithFtp?.Dispose();
            base.Dispose();
        }

    }
}
