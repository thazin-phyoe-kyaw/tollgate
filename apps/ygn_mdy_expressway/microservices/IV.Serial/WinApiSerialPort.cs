using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace IV.Serial {
    public class WinApiSerialPort : IDisposable {
        private const string Kernel32 = "kernel32.dll";

        [DllImport(Kernel32, SetLastError = true)]
        private static extern IntPtr CreateFile(
            string lpFileName,
            uint dwDesiredAccess,
            uint dwShareMode,
            IntPtr lpSecurityAttributes,
            uint dwCreationDisposition,
            uint dwFlagsAndAttributes,
            IntPtr hTemplateFile);

        [DllImport(Kernel32)]
        private static extern bool CloseHandle(IntPtr hObject);

        [DllImport(Kernel32, SetLastError = true)]
        private static extern bool GetCommState(IntPtr hFile, ref DCB lpDCB);

        [DllImport(Kernel32, SetLastError = true)]
        private static extern bool SetCommState(IntPtr hFile, ref DCB lpDCB);

        [DllImport(Kernel32, SetLastError = true)]
        private static extern bool ReadFile(IntPtr hFile, byte[] lpBuffer, uint nNumberOfBytesToRead, out uint lpNumberOfBytesRead, IntPtr lpOverlapped);

        [DllImport(Kernel32, SetLastError = true)]
        private static extern bool WriteFile(IntPtr hFile, byte[] lpBuffer, uint nNumberOfBytesToWrite, out uint lpNumberOfBytesWritten, IntPtr lpOverlapped);

        [StructLayout(LayoutKind.Sequential)]
        private struct DCB {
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

            // Flag constants
            public const uint fBinary = 0x00000001;
            public const uint fParity = 0x00000002;
        }

        private IntPtr _hSerialPort;
        private string _portName;
        private uint _baudRate;

        public bool IsOpen => _hSerialPort != IntPtr.Zero && _hSerialPort != (IntPtr)(-1);
        public bool IsClose => _hSerialPort == IntPtr.Zero || _hSerialPort == (IntPtr)(-1);

        public WinApiSerialPort(string portName, uint baudRate) {
            _portName = portName;
            _baudRate = baudRate;
            _hSerialPort = IntPtr.Zero;
        }

        public bool Open() {
            _hSerialPort = CreateFile(
                $"\\\\.\\{_portName}",
                0xC0000000, // GENERIC_READ | GENERIC_WRITE
                0,
                IntPtr.Zero,
                3, // OPEN_EXISTING
                0,
                IntPtr.Zero);

            if (IsClose) {
                Debug.WriteLine($"Failed to create file handle. Error: {Marshal.GetLastWin32Error()}");
                return false;
            }

            DCB dcb = new DCB();
            dcb.DCBlength = (uint)Marshal.SizeOf(dcb);

            if (!GetCommState(_hSerialPort, ref dcb)) {
                Debug.WriteLine($"GetCommState failed with error: {Marshal.GetLastWin32Error()}");
                Close();
                return false;
            }

            // Set the minimal DCB values
            dcb.BaudRate = _baudRate;
            dcb.ByteSize = 8;
            dcb.Parity = 0; // NOPARITY
            dcb.StopBits = 0; // ONESTOPBIT

            // Set only the fBinary flag initially
            dcb.Flags = DCB.fBinary;

            if (!SetCommState(_hSerialPort, ref dcb)) {
                var error = Marshal.GetLastWin32Error();
                Debug.WriteLine($"SetCommState failed with error: {error}");
                //Close();
                return true;
            }

            return true;
        }

        public bool Open(string portName, uint baudRate) {
            _portName = portName;
            _baudRate = baudRate;
            return Open();
        }

        public void Close() {
            if (IsOpen) {
                CloseHandle(_hSerialPort);
                _hSerialPort = IntPtr.Zero;
            }
        }

        public bool Write(string data) {
            if (IsClose) {
                var ret = Open();
                if (ret == false) {
                    return false;
                }
            }

            byte[] buffer = Encoding.ASCII.GetBytes(data);
            return WriteFile(_hSerialPort, buffer, (uint)buffer.Length, out _, IntPtr.Zero);
        }

        public bool Write(byte[] data) {
            if (IsClose) {
                var ret = Open();
                if (ret == false) {
                    return false;
                }
            }

            return WriteFile(_hSerialPort, data, (uint)data.Length, out _, IntPtr.Zero);
        }

        public string? Read(uint numBytes) {
            if (IsClose) {
                var ret = Open();
                if (ret == false) {
                    return null;
                }
            }

            byte[] buffer = new byte[numBytes];
            if (ReadFile(_hSerialPort, buffer, numBytes, out uint bytesRead, IntPtr.Zero)) {
                return Encoding.ASCII.GetString(buffer, 0, (int)bytesRead);
            }
            return null;
        }

        public byte[]? ReadBytes(uint numBytes) {
            if (IsClose) {
                var ret = Open();
                if (ret == false) {
                    return null;
                }
            }

            byte[] buffer = new byte[numBytes];
            if (ReadFile(_hSerialPort, buffer, numBytes, out uint bytesRead, IntPtr.Zero)) {
                byte[] result = new byte[bytesRead];
                Array.Copy(buffer, result, bytesRead);
                return result;
            }
            return null;
        }

        public void Dispose() {
            Close();
        }
    }
}
