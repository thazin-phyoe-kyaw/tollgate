using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Disposables;
using System.Text;
using System.Threading.Tasks;

namespace IV.LoadCellController {
    internal class Worker : BackgroundService {
        private readonly ILogger<Worker> _logger;
        private readonly AppSettings _settings;
        private readonly CompositeDisposable _disposer = new();

        public Worker(ILogger<Worker> logger, AppSettings settings) {
            _logger = logger;
            _settings = settings;

        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken) {

        }

        public override async Task StartAsync(CancellationToken cancellationToken) {

            //Console.WriteLine("Service Start");
            _logger.Log(LogLevel.Information, "Service Start");

            


            await base.StartAsync(cancellationToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken) {


            _disposer.Dispose();

            await base.StopAsync(cancellationToken);

            //Console.WriteLine("Service Stop");
            _logger.Log(LogLevel.Information, "Service Stop");
        }

        public override void Dispose() {
            base.Dispose();
        }
    }
}
