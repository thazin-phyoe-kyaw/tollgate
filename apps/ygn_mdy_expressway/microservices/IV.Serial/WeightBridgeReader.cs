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

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetCommState(IntPtr hFile, ref DCB lpDCB);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetCommState(IntPtr hFile, [In] ref DCB lpDCB);

        [StructLayout(LayoutKind.Sequential)]
        private struct DCB {
            public uint DCBlength;
            public uint BaudRate;
            public uint fBinary;
            public uint fParity;
            public uint fOutxCtsFlow;
            public uint fOutxDsrFlow;
            public uint fDtrControl;
            public uint fDsrSensitivity;
            public uint fTXContinueOnXoff;
            public uint fOutX;
            public uint fInX;
            public uint fErrorChar;
            public uint fNull;
            public uint fRtsControl;
            public uint fAbortOnError;
            public uint fDummy2;
            public ushort wReserved;
            public ushort XonLim;
            public ushort XoffLim;
            public byte ByteSize;
            public byte Parity;
            public byte StopBits;
            public char XonChar;
            public char XoffChar;
            public char ErrorChar;
            public char EofChar;
            public char EvtChar;
            public ushort wReserved1;
        }

        private const uint GENERIC_READ = 0x80000000;
        private const uint GENERIC_WRITE = 0x40000000;
        private const uint OPEN_EXISTING = 3;

        private IntPtr _hSerial;
        private bool _keepReading;
        private const char _startCharacter = '+';
        private const int _messageLength = 9;
        private const int _dataLength = 6;
        //private HashSet<string> uniqueData;

        private readonly ISubject<int> _weightData = new Subject<int>();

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

            DCB dcb = new DCB();
            if (!GetCommState(hSerial, ref dcb)) {
                CloseHandle(hSerial);
                throw new IOException("Unable to get comm state");
            }

            dcb.BaudRate = baudRate;
            dcb.ByteSize = 8;
            dcb.Parity = 0; // NOPARITY
            dcb.StopBits = 1; // ONESTOPBIT

            if (!SetCommState(_hSerial, ref dcb)) {
                CloseHandle(_hSerial);
                throw new IOException("Unable to set comm state");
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
            _weightData.OnCompleted();
        }

        private void ReadData(int bufferSize) {
            byte[] buffer = new byte[bufferSize];

            string incomingBuffer = "";

            while (_keepReading) {
                if (_hSerial != IntPtr.Zero) {
                    bool success = ReadFile(_hSerial, buffer, (uint)buffer.Length, out uint bytesRead, IntPtr.Zero);

                    if (success && bytesRead > 0) {
                        string receivedData = Encoding.ASCII.GetString(buffer, 0, (int)bytesRead);
                        incomingBuffer += receivedData;
                        var messages = incomingBuffer.Split(_startCharacter);
                        var lastPart = messages[messages.Length - 1];
                        for (int i = 0; i < messages.Length - 1; i++) {
                            var part = messages[i];
                            if(part.Length == _messageLength) {
                                if(int.TryParse(part.AsSpan(0, _dataLength), out int weight)) {
                                    _weightData.OnNext(weight);
                                }
                            }
                        }
                        if(lastPart.Length == 9) {
                            if (int.TryParse(lastPart.AsSpan(0, _dataLength), out int weight)) {
                                _weightData.OnNext(weight);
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
