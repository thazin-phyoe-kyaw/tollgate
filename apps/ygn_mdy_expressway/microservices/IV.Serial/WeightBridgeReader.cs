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

        // Define DCB structure
        [StructLayout(LayoutKind.Sequential)]
        public struct DCB {
            public uint DCBlength;
            public uint BaudRate;
            public uint Flags;
            public ushort wReserved;
            public ushort XonLim;
            public ushort XoffLim;
            public byte ByteSize;
            public byte Parity;
            public byte StopBits;
            public byte XonChar;
            public byte XoffChar;
            public byte ErrorChar;
            public byte EofChar;
            public byte EvtChar;
            public ushort wReserved1;
        }

        // Define COMMTIMEOUTS structure
        [StructLayout(LayoutKind.Sequential)]
        public struct COMMTIMEOUTS {
            public uint ReadIntervalTimeout;
            public uint ReadTotalTimeoutMultiplier;
            public uint ReadTotalTimeoutConstant;
            public uint WriteTotalTimeoutMultiplier;
            public uint WriteTotalTimeoutConstant;
        }

        // Import GetCommState from kernel32.dll
        [DllImport("kernel32.dll")]
        private static extern bool GetCommState(IntPtr hFile, ref DCB lpDCB);

        // Import SetCommState from kernel32.dll
        [DllImport("kernel32.dll")]
        private static extern bool SetCommState(IntPtr hFile, ref DCB lpDCB);

        // Import SetCommTimeouts from kernel32.dll
        [DllImport("kernel32.dll")]
        private static extern bool SetCommTimeouts(IntPtr hFile, ref COMMTIMEOUTS lpCommTimeouts);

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
        private readonly uint _baudRate = 9600;

        public WeightBridgeReader(string comPortName, uint baudRate = 9600) {
            _comPortName = @"\\.\" + comPortName.ToUpper();
            _baudRate = baudRate;
        }

        public bool OpenPort() {
            _hSerial = CreateFile(_comPortName, GENERIC_READ | GENERIC_WRITE, 0, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

            if (_hSerial == IntPtr.Zero) {
                throw new IOException("Unable to open serial port");
            }

            // Configure the serial port
            DCB dcbSerialParams = new DCB();
            dcbSerialParams.DCBlength = (uint)Marshal.SizeOf(dcbSerialParams);

            if (!GetCommState(_hSerial, ref dcbSerialParams)) {
                Console.WriteLine("Error getting serial port state");
                return false;
            }

            dcbSerialParams.BaudRate = 9600;
            dcbSerialParams.ByteSize = 8;
            dcbSerialParams.StopBits = 1; // ONESTOPBIT
            dcbSerialParams.Parity = 0;   // NOPARITY

            if (!SetCommState(_hSerial, ref dcbSerialParams)) {
                Console.WriteLine("Error setting serial port state. But it is Ok");
                return true;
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
                try {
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
                    }

                    Thread.Sleep(40); // Adjust the sleep duration as needed
                }
                catch(Exception ex) {
                    this.ClosePort();
                    Thread.Sleep(300);
                    this.OpenPort();
                }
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