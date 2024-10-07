using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Subjects;
using System.Text;
using System.Threading.Tasks;

namespace IV.Serial {
    public class WeightBridgeDataReader : IDisposable {
        private string _comPort;
        private uint _baudRate = 9600;
        private bool _keepReading;

        private const char _startCharacter = '+';
        private const int _messageLength = 11;
        private const int _dataLength = 6;

        public readonly ISubject<int> WeightData = new Subject<int>();

        private readonly WinApiSerialPort _winApiSerialPort;

        public WeightBridgeDataReader(string comPort, int baudRate = 9600) {
            _comPort = @"\\.\" + comPort.ToUpper();
            _baudRate = (uint)baudRate;
            _winApiSerialPort = new(_comPort, _baudRate);
        }

        public void Start() {
            if (_winApiSerialPort.IsClose) {
                _winApiSerialPort.Open();
            }
        }

        public void Stop() {
            _winApiSerialPort.Close();
            WeightData.OnCompleted();
        }

        public void Dispose() {
            Stop();
        }

        private void ReadData(int bufferSize) {
            string incomingBuffer = "";

            while (_keepReading) {
                try {
                    var buffer = _winApiSerialPort.ReadBytes((uint)bufferSize);
                    if (buffer != null && buffer.Length > 0) {

                        var receivedData = Encoding.Default.GetString(buffer);
                        incomingBuffer += receivedData;
                        var messages = incomingBuffer.Split(_startCharacter);
                        var lastPart = messages[messages.Length - 1];
                        for (int i = 0; i < messages.Length - 1; i++) {
                            var part = messages[i];
                            if (part.Length == _messageLength) {
                                if (int.TryParse(part.AsSpan(0, _dataLength), out int weight)) {
                                    WeightData.OnNext(weight);
                                }
                            }
                        }
                        if (lastPart.Length == _messageLength) {
                            if (int.TryParse(lastPart.AsSpan(0, _dataLength), out int weight)) {
                                WeightData.OnNext(weight);
                            }
                            incomingBuffer = "";
                        }
                        else {
                            incomingBuffer = lastPart;
                        }
                    }


                    Thread.Sleep(50); // Adjust the sleep duration as needed
                }
                catch (Exception ex) {
                    _winApiSerialPort.Close();
                    Thread.Sleep(300);
                    _winApiSerialPort.Open();
                }
            }
        }
    }
}
