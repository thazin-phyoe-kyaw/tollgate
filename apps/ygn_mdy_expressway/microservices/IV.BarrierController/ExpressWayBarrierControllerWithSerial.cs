using IV.Interfaces;
using IV.Serial;
using Microsoft.Extensions.Logging;

namespace IV.BarrierController {
    public class ExpressWayBarrierControllerWithSerial : IBarrierController {
        string _signalOpenBarrierUp = "55560000000101AD";
        string _signalCloseBarrierUp = "55560000000102AE";

        string _signalOpenBarrierDown = "55560000000201AE";
        string _signalCloseBarrierDown = "55560000000202AF";

        private readonly ILogger _logger;

        private bool _isVIP = false;

        private readonly SerialPortWithWinApi _serialPortWithWinApi;

        private string ComPortName { get; }

        public ExpressWayBarrierControllerWithSerial(BarrierConfig config) : this (null, config.ComPortName) {
        }

        public ExpressWayBarrierControllerWithSerial(ILogger logger, string comPortName) {
            _serialPortWithWinApi = new(comPortName);

            _logger = logger;
            ComPortName = comPortName;
        }

        public bool Close() {
            if(_isVIP) {
                _serialPortWithWinApi.SendHexData(_signalCloseBarrierUp);
                Thread.Sleep(200);
            }
            _serialPortWithWinApi.SendHexData(_signalOpenBarrierDown);
            Thread.Sleep(500);
            _serialPortWithWinApi.SendHexData(_signalCloseBarrierDown);
            return true;
        }

        public bool Open() {
            _serialPortWithWinApi.SendHexData(_signalOpenBarrierUp);
            Thread.Sleep(500);
            _serialPortWithWinApi.SendHexData(_signalCloseBarrierUp);

            return true;
        }

        public bool OpenAndHold() {
            _serialPortWithWinApi.SendHexData(_signalOpenBarrierUp);
            _isVIP = true;
            return true;
        }

        public void Initialize() {
            _serialPortWithWinApi.Initialize();
        }

        public void Dispose() {
            _serialPortWithWinApi.Dispose();
        }
    }
}
