using CP.IO.Ports;
using Microsoft.Extensions.Logging;
using Reactive.Bindings.Extensions;
using ReactiveMarbles.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Text;
using System.Threading.Tasks;

namespace IV.LoadCell {
    public class LoadCellController: IDisposable {
        private readonly ILogger _logger;
        private readonly int _serialPort;
        private readonly int _baudRate;
        private SerialPortRx _sp;
        private readonly CompositeDisposable _dis = new CompositeDisposable();

        private readonly ISubject<decimal> _weightData = new Subject<decimal>();
        public IObservable<decimal> WeightData => _weightData.Retry().Publish().RefCount();

        public bool IsSerialPortOpen => _sp != null && _sp.IsOpen;

        private void Dispose(bool disposing) {
            try {
                _dis.Dispose();

                CloseComPort();
            }
            catch {

            }

            ReleaseUnmanagedResources();

            if (disposing) {

            }

        }

        public void Dispose() {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void ReleaseUnmanagedResources() {
        }

        ~LoadCellController() {
            Dispose(false);
        }

        private void CloseComPort() {
            try {
                if (_sp != null) {
                    if (_sp.IsOpen) {
                        _sp.Close();
                    }
                    _sp.Dispose();
                    _sp = null;
                }
            }
            catch (Exception ex) {
                _logger.LogError(ex, ex.ToString());
            }
        }

        public LoadCellController(ILogger logger, int serialPort, int baudRate = 9600) {
            _serialPort = serialPort;
            _baudRate = baudRate;
            _logger = logger;
        }

        public void InitializeSerialPort() {
            _sp = new SerialPortRx($"COM{_serialPort}", _baudRate);
            SerialPortRx.PortNames().ForEach().Subscribe(name => {
                _logger.LogInformation($"Load Cell : {name}");
            }).AddTo(_dis);
            var startChar = (0x02).AsObservable();
            var endChar = (0x03).AsObservable();

            _sp.DataReceived.BufferUntil(startChar, endChar, 100).DistinctUntilChanged().Subscribe(data => {
                var weight = GetWeightSerialData(data);
                _weightData.OnNext(weight);

            }, _weightData.OnCompleted).AddTo(_dis);

            _sp.ErrorReceived.Subscribe(ex => _logger.LogError(ex, ex.Message)).AddTo(_dis);

            _sp.Open();
        }

        private decimal GetWeightSerialData(string data) {
            var tmp = data.Substring(1, data.Length - 2);
            if (ValidateChecksum(tmp)) {
                var data1 = tmp.Substring(0, tmp.Length - 2);
                var data2 = data1.Insert(data1.Length - 1, ".");
                if (decimal.TryParse(data2, out var i)) {
                    return i;
                }
            }

            return -999;
        }

        static int GetChecksum(string str) {
            int hashValue = 0;
            for (int index = 0; index < str.Length; index++) {
                hashValue = hashValue ^ (byte)str[index];
            }
            return hashValue;
        }

        static bool ValidateChecksum(string str) {
            try {
                var data1 = str.Substring(0, str.Length - 2);
                var checksum1 = GetChecksum(data1);
                var checksum2 = Convert.ToInt32($"0x{str.Substring(str.Length - 2, 2)}", 16);
                return checksum1 == checksum2;
            }
            catch {

            }
            return false;
        }
    }
}
