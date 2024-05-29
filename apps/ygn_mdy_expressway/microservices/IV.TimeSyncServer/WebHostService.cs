using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using System.Threading;
using System.Threading.Tasks;

namespace IV.TimeSyncServer {
    public class WebHostService : IHostedService {
        private readonly IWebHost _webHost;

        public WebHostService(IWebHost webHost) {
            _webHost = webHost;
        }

        public Task StartAsync(CancellationToken cancellationToken) {
            return _webHost.StartAsync(cancellationToken);
        }

        public Task StopAsync(CancellationToken cancellationToken) {
            return _webHost.StopAsync(cancellationToken);
        }
    }
}
