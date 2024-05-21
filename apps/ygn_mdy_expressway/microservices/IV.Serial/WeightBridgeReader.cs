using System.IO;
using System.Reactive.Subjects;
using System.Runtime.InteropServices;
using System.Text;

namespace IV.Serial {
    public class WeightBridgeReader : IDisposable {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr CreateFile(
            string lpFileName,
            uint dwDesiredAccess,
            uint dwShareMode,
            IntPtr lpSecurityAttributes,
            uint dwCreationDisposition,
            uint dwFlagsAndAttributes,
            IntPtr hTemplateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ReadFile(
            IntPtr hFile,
            byte[] lpBuffer,
            uint nNumberOfBytesToRead,
            out uint lpNumberOfBytesRead,
            IntPtr lpOverlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool WriteFile(
            IntPtr hFile,
            byte[] lpBuffer,
            uint nNumberOfBytesToWrite,
            out uint lpNumberOfBytesWritten,
            IntPtr lpOverlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CloseHandle(IntPtr hObject);

        private const uint GENERIC_READ = 0x80000000;
        private const uint GENERIC_WRITE = 0x40000000;
        private const uint OPEN_EXISTING = 3;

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
            _hSerial = CreateFile(_comPortName, GENERIC_READ | GENERIC_WRITE, 0, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

            if (_hSerial == IntPtr.Zero) {
                throw new IOException("Unable to open serial port");
            }

            return true;
        }

        public void ClosePort() {
            if (_hSerial != IntPtr.Zero) {
                CloseHandle(_hSerial);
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
                    bool success = ReadFile(_hSerial, buffer, (uint)buffer.Length, out uint bytesRead, IntPtr.Zero);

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
