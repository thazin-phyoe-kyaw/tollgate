using System.IO;
using System.Reactive.Subjects;
using System.Runtime.InteropServices;
using System.Text;

namespace IV.Serial {
    public class WeightBridgeReader : IDisposable {
        private IntPtr _hSerial;
        private bool _keepReading;
        private const char _startCharacter = '+';
        private const int _messageLength = 11;
        private const int _dataLength = 6;
        //private HashSet<string> uniqueData;

        public readonly ISubject<int> WeightData = new Subject<int>();

        private readonly string _comPortName = "";

        public WeightBridgeReader(string comPortName) {
            _comPortName = @"\\.\" + comPortName.ToUpper();
        }

        public bool OpenPort() {
            _hSerial = WinApi.CreateFile(_comPortName, WinApi.GENERIC_READ | WinApi.GENERIC_WRITE, 0, IntPtr.Zero, WinApi.OPEN_EXISTING, 0, IntPtr.Zero);

            if (_hSerial == IntPtr.Zero) {
                throw new IOException("Unable to open serial port");
            }

            // Configure the serial port
            WinApi.DCB dcbSerialParams = new WinApi.DCB();
            dcbSerialParams.DCBlength = (uint)Marshal.SizeOf(dcbSerialParams);

            if (!WinApi.GetCommState(_hSerial, ref dcbSerialParams)) {
                Console.WriteLine("Error getting serial port state");
                return false;
            }

            dcbSerialParams.BaudRate = 9600;
            dcbSerialParams.ByteSize = 8;
            dcbSerialParams.StopBits = 1; // ONESTOPBIT
            dcbSerialParams.Parity = 0;   // NOPARITY

            if (!WinApi.SetCommState(_hSerial, ref dcbSerialParams)) {
                Console.WriteLine("Error setting serial port state");
                return false;
            }


            return true;
        }

        public void ClosePort() {
            if (_hSerial != IntPtr.Zero) {
                WinApi.CloseHandle(_hSerial);
                _hSerial = IntPtr.Zero;
            }
        }

        public void StartReading(int bufferSize) {
            _keepReading = true;
            Thread readThread = new Thread(() => ReadData(bufferSize));
            readThread.Start();
        }

        public void StopReading() {
            _keepReading = false;
            WeightData.OnCompleted();
        }

        private void ReadData(int bufferSize) {
            byte[] buffer = new byte[bufferSize];

            string incomingBuffer = "";

            while (_keepReading) {
                if (_hSerial != IntPtr.Zero) {
                    bool success = WinApi.ReadFile(_hSerial, buffer, (uint)buffer.Length, out uint bytesRead, IntPtr.Zero);

                    if (success && bytesRead > 0) {
                        string receivedData = Encoding.Default.GetString(buffer, 0, (int)bytesRead);
                        //+00000001B\u0003\u0002
                        incomingBuffer += receivedData;
                        var messages = incomingBuffer.Split(_startCharacter);
                        var lastPart = messages[messages.Length - 1];
                        for (int i = 0; i < messages.Length - 1; i++) {
                            var part = messages[i];
                            if(part.Length == _messageLength) {
                                if(int.TryParse(part.AsSpan(0, _dataLength), out int weight)) {
                                    WeightData.OnNext(weight);
                                }
                            }
                        }
                        if(lastPart.Length == _messageLength) {
                            if (int.TryParse(lastPart.AsSpan(0, _dataLength), out int weight)) {
                                WeightData.OnNext(weight);
                            }
                            incomingBuffer = "";
                        }
                        else {
                            incomingBuffer = lastPart;
                        }
                    }
                }

                Thread.Sleep(20); // Adjust the sleep duration as needed
            }
        }

        public void Dispose() {
            try {
                StopReading();
                ClosePort();
            }
            catch { }
        }
    }
}
