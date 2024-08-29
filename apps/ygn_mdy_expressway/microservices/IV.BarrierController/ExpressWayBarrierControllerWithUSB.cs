using IV.Dingtian;
using IV.Interfaces;
using IV.Serial;
using IV.SerialRelay;
using IV.USBRelay;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.BarrierController {
    public class ExpressWayBarrierControllerWithUSB : IBarrierController {

        private USBRelayController _usbRelayController;

        private readonly ILogger _logger;
        private int _openRelayNo = 1;
        private int _closeRelayNo = 2;
        private bool _isOpenAndHold = false;

        private int _commandDely = 300; //ms

        public ExpressWayBarrierControllerWithUSB(BarrierConfig config) : this(config.OpenRelayNo, config.CloseRelayNo, config.UsbRelayId, config.HidProductName) {
        }

        public ExpressWayBarrierControllerWithUSB(int openRelayNo, int closeRelayNo, string usbRelayId, string hidProductName) {
            _usbRelayController = new(usbRelayId, hidProductName);
            _openRelayNo = openRelayNo;
            _closeRelayNo = closeRelayNo;

        }

        public bool Close() {
            try {
                if (_isOpenAndHold) {
                    _isOpenAndHold = false;
                    _usbRelayController.CloseChannel(_openRelayNo);
                    Thread.Sleep(_commandDely);
                }
                _usbRelayController.OpenChannel(_closeRelayNo);
                Thread.Sleep(_commandDely);
                _usbRelayController.CloseChannel(_closeRelayNo);
            }
            catch {

            }
            return true;
        }

        public void Dispose() {
            _usbRelayController.Close();
        }

        public void Initialize() {
            _usbRelayController.Initialize();
        }

        public bool Open() {
            try {
                _usbRelayController.OpenChannel(_openRelayNo);
                Thread.Sleep(_commandDely);
                _usbRelayController.CloseChannel(_openRelayNo);
            }
            catch {

            }
            return true;
        }

        public bool OpenAndHold() {
            try {
                _usbRelayController.OpenChannel(_openRelayNo);
                _isOpenAndHold = true;
            }
            catch {

            }
            return true;
        }
    }
}
