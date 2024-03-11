using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IV.ZKAnpr;

namespace TGMS.TollCollector.LprCameras {
    internal class ZkPlayer : CameraPlayer {
        private readonly AnprController _anprController;
        private readonly string _ip;
        private readonly int _port = 80;

        public ZkPlayer(string url, IntPtr hWnd) : base(url, hWnd) {
            var ipParts = url.Split(":");
            _ip = ipParts[0];
            if (ipParts.Length > 1) {
                int.TryParse(ipParts[1], out _port);
            }

            _anprController = new AnprController(_ip, _port);
        }

        public override void Dispose() {
            _anprController.Dispose();
        }

        public override void Start() {
            _anprController.InitializeAsync(_hWnd);
        }
    }
}
