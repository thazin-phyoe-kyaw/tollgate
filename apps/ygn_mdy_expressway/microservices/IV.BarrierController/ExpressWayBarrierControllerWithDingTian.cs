using IV.Dingtian;
using IV.Interfaces;
using Microsoft.Extensions.Logging;

namespace IV.BarrierController {
    public class ExpressWayBarrierControllerWithDingTian : IBarrierController {
        private DingtianController _relay;

        private readonly ILogger<DingtianController> _logger;
        private string _openRelayNo = "1";
        private string _closeRelayNo = "2";
        private bool _isVIP = false;

        public ExpressWayBarrierControllerWithDingTian(ILogger<DingtianController> logger, string openRelayNo, string closeRelayNo, string ipaddress, int port = 6001) {
            _logger = logger;
            _relay = new(logger, ipaddress, port);
            _openRelayNo = openRelayNo;
            _closeRelayNo = closeRelayNo;

        }
        public bool Close() {
            try {
                if(_isVIP) {
                    _relay.SendTcpPacket(_openRelayNo, RelayStatus.OFF);
                    Thread.Sleep(200);
                }
                _relay.SendTcpPacket(_closeRelayNo, RelayStatus.ON);
                Thread.Sleep(500);
                _relay.SendTcpPacket(_closeRelayNo, RelayStatus.OFF);
                return true;
            }
            catch (Exception ex) {
                _logger.LogError(ex.Message);
            }
            return false;
        }

        public bool Open() {
            try {
                _relay.SendTcpPacket(_openRelayNo, RelayStatus.ON);
                Thread.Sleep(500);
                _relay.SendTcpPacket(_openRelayNo, RelayStatus.OFF);
                return true;
            }
            catch (Exception ex) {
                _logger.LogError(ex.Message);
            }
            return false;
        }

        public bool OpenAndHold() {
            try {
                _relay.SendTcpPacket(_openRelayNo, RelayStatus.ON);
                _isVIP = true;
                return true;
            }
            catch (Exception ex) {
                _logger.LogError(ex.Message);
            }
            return false;
        }

        public void Initialize() {
        }

        public void Dispose() {
        }
    }
}
