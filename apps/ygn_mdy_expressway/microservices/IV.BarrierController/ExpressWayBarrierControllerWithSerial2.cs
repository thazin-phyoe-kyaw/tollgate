using IV.Interfaces;
using IV.SerialRelay;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.BarrierController {
    public class ExpressWayBarrierControllerWithSerial2 : IBarrierController {
        private SerialRelayController _serialRelayController;
        private int _openRelayNo;
        private int _closeRelayNo;

        private bool _isOpenAndHold = false;

        private int _commandDely = 300; //ms

        public ExpressWayBarrierControllerWithSerial2(BarrierConfig config) : this(config.OpenRalayNo, config.CloseRelayNo, config.ComPortName) {
        }
        public ExpressWayBarrierControllerWithSerial2(int openRelayNo, int closeRelayNo, string comPortName) {
            _serialRelayController = new(comPortName);
            _openRelayNo = openRelayNo;
            _closeRelayNo = closeRelayNo;
        }

        public bool Close() {
            ActionWithReinitialize(() => {
                if (_isOpenAndHold) {
                    _isOpenAndHold = false;
                    var status3 = _serialRelayController.CloseChannel(_openRelayNo);
                    Thread.Sleep(_commandDely);
                }
                var status1 = _serialRelayController.OpenChannel(_closeRelayNo);
                Thread.Sleep(_commandDely);
                var status2 = _serialRelayController.CloseChannel(_closeRelayNo);
            });

            return true;
        }



        public void Dispose() {
            _serialRelayController.Close();
        }

        public void Initialize() {
            _serialRelayController.Initialize();
        }

        public bool Open() {
            ActionWithReinitialize(() => {
                var status1 = _serialRelayController.OpenChannel(_openRelayNo);
                Thread.Sleep(_commandDely);
                var status2 = _serialRelayController.CloseChannel(_openRelayNo);
            });
            return true;
        }

        public bool OpenAndHold() {
            ActionWithReinitialize(() => {
                var status = _serialRelayController.OpenChannel(_openRelayNo);
                _isOpenAndHold = true;
            });
            return true;
        }

        private void ActionWithReinitialize(Action action) {
            try {
                action();
            }
            catch (Exception ex) {
                _serialRelayController.Close();
                Thread.Sleep(_commandDely);
                _serialRelayController.Initialize();

                Thread.Sleep(_commandDely);
                action();
            }
        }
    }
}
