using System;
using System.Runtime.InteropServices;
using System.Text;

public class WinApiSerialPort2 : IDisposable {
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

    [System.Runtime.InteropServices.StructLayoutAttribute(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public struct DCB {

        ///DWORD->unsigned int

        public uint DCBlength;
        ///DWORD->unsigned int

        public uint BaudRate;
        ///fBinary : 1
        ///fParity : 1
        ///fOutxCtsFlow : 1
        ///fOutxDsrFlow : 1
        ///fDtrControl : 2
        ///fDsrSensitivity : 1
        ///fTXContinueOnXoff : 1
        ///fOutX : 1
        ///fInX : 1
        ///fErrorChar : 1
        ///fNull : 1
        ///fRtsControl : 2
        ///fAbortOnError : 1
        ///fDummy2 : 17

        public uint bitvector1;
        ///WORD->unsigned short

        public ushort wReserved;
        ///WORD->unsigned short

        public ushort XonLim;
        ///WORD->unsigned short

        public ushort XoffLim;
        ///BYTE->unsigned char

        public byte ByteSize;
        ///BYTE->unsigned char

        public byte Parity;
        ///BYTE->unsigned char

        public byte StopBits;
        ///char

        public byte XonChar;
        ///char

        public byte XoffChar;
        ///char

        public byte ErrorChar;
        ///char

        public byte EofChar;
        ///char

        public byte EvtChar;
        ///WORD->unsigned short

        public ushort wReserved1;
        public uint fBinary {
            get { return Convert.ToUInt32((this.bitvector1 & 1u)); }
            set { this.bitvector1 = Convert.ToUInt32((value | this.bitvector1)); }
        }

        public uint fParity {
            get { return Convert.ToUInt32(((this.bitvector1 & 2u) / 2)); }
            set { this.bitvector1 = Convert.ToUInt32(((value * 2) | this.bitvector1)); }
        }

        public uint fOutxCtsFlow {
            get { return Convert.ToUInt32(((this.bitvector1 & 4u) / 4)); }
            set { this.bitvector1 = Convert.ToUInt32(((value * 4) | this.bitvector1)); }
        }

        public uint fOutxDsrFlow {
            get { return Convert.ToUInt32(((this.bitvector1 & 8u) / 8)); }
            set { this.bitvector1 = Convert.ToUInt32(((value * 8) | this.bitvector1)); }
        }

        public uint fDtrControl {
            get { return Convert.ToUInt32(((this.bitvector1 & 48u) / 16)); }
            set { this.bitvector1 = Convert.ToUInt32(((value * 16) | this.bitvector1)); }
        }

        public uint fDsrSensitivity {
            get { return Convert.ToUInt32(((this.bitvector1 & 64u) / 64)); }
            set { this.bitvector1 = Convert.ToUInt32(((value * 64) | this.bitvector1)); }
        }

        public uint fTXContinueOnXoff {
            get { return Convert.ToUInt32(((this.bitvector1 & 128u) / 128)); }
            set { this.bitvector1 = Convert.ToUInt32(((value * 128) | this.bitvector1)); }
        }

        public uint fOutX {
            get { return Convert.ToUInt32(((this.bitvector1 & 256u) / 256)); }
            set { this.bitvector1 = Convert.ToUInt32(((value * 256) | this.bitvector1)); }
        }

        public uint fInX {
            get { return Convert.ToUInt32(((this.bitvector1 & 512u) / 512)); }
            set { this.bitvector1 = Convert.ToUInt32(((value * 512) | this.bitvector1)); }
        }

        public uint fErrorChar {
            get { return Convert.ToUInt32(((this.bitvector1 & 1024u) / 1024)); }
            set { this.bitvector1 = Convert.ToUInt32(((value * 1024) | this.bitvector1)); }
        }

        public uint fNull {
            get { return Convert.ToUInt32(((this.bitvector1 & 2048u) / 2048)); }
            set { this.bitvector1 = Convert.ToUInt32(((value * 2048) | this.bitvector1)); }
        }

        public uint fRtsControl {
            get { return Convert.ToUInt32(((this.bitvector1 & 12288u) / 4096)); }
            set { this.bitvector1 = Convert.ToUInt32(((value * 4096) | this.bitvector1)); }
        }

        public uint fAbortOnError {
            get { return Convert.ToUInt32(((this.bitvector1 & 16384u) / 16384)); }
            set { this.bitvector1 = Convert.ToUInt32(((value * 16384) | this.bitvector1)); }
        }

        public uint fDummy2 {
            get { return Convert.ToUInt32(((this.bitvector1 & 4294934528u) / 32768)); }
            set { this.bitvector1 = Convert.ToUInt32(((value * 32768) | this.bitvector1)); }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct DCB2 {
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
        public const uint fOutxCtsFlow = 0x00000004;
        public const uint fOutxDsrFlow = 0x00000008;
        public const uint fDtrControlMask = 0x00000030;
        public const uint fDsrSensitivity = 0x00000040;
        public const uint fTXContinueOnXoff = 0x00000080;
        public const uint fOutX = 0x00000100;
        public const uint fInX = 0x00000200;
        public const uint fErrorChar = 0x00000400;
        public const uint fNull = 0x00000800;
        public const uint fRtsControlMask = 0x00003000;
        public const uint fAbortOnError = 0x00004000;
    }

    private IntPtr _hSerialPort;

    public bool Open(string portName, uint baudRate) {
        _hSerialPort = CreateFile(
            $"\\\\.\\{portName}",
            0xC0000000, // GENERIC_READ | GENERIC_WRITE
            0,
            IntPtr.Zero,
            3, // OPEN_EXISTING
            0,
            IntPtr.Zero);

        if (_hSerialPort == IntPtr.Zero || _hSerialPort == (IntPtr)(-1)) {
            Console.WriteLine($"Failed to create file handle. Error: {Marshal.GetLastWin32Error()}");
            return false;
        }

        DCB dcb = new DCB();
        dcb.DCBlength = (uint)Marshal.SizeOf(dcb);

        if (!GetCommState(_hSerialPort, ref dcb)) {
            Console.WriteLine($"GetCommState failed with error: {Marshal.GetLastWin32Error()}");
            Close();
            return false;
        }

        // Set the DCB values
        dcb.BaudRate = baudRate;
        dcb.ByteSize = 8;
        dcb.Parity = 0; // NOPARITY
        dcb.StopBits = 0; // ONESTOPBIT

        // Set flags
        //dcb.Flags = DCB.fBinary | DCB.fParity; // Only setting fBinary and fParity

        if (!SetCommState(_hSerialPort, ref dcb)) {
            var errCode = Marshal.GetLastWin32Error();
            Console.WriteLine($"SetCommState failed with error: {errCode}");
            Close();
            return false;
        }

        return true;
    }

    public void Close() {
        if (_hSerialPort != IntPtr.Zero && _hSerialPort != (IntPtr)(-1)) {
            CloseHandle(_hSerialPort);
            _hSerialPort = IntPtr.Zero;
        }
    }

    public bool Write(string data) {
        if (_hSerialPort == IntPtr.Zero || _hSerialPort == (IntPtr)(-1)) {
            return false;
        }

        byte[] buffer = Encoding.ASCII.GetBytes(data);
        return WriteFile(_hSerialPort, buffer, (uint)buffer.Length, out _, IntPtr.Zero);
    }

    public bool Write(byte[] data) {
        if (_hSerialPort == IntPtr.Zero || _hSerialPort == (IntPtr)(-1)) {
            return false;
        }

        return WriteFile(_hSerialPort, data, (uint)data.Length, out _, IntPtr.Zero);
    }

    public string Read(uint numBytes) {
        if (_hSerialPort == IntPtr.Zero || _hSerialPort == (IntPtr)(-1)) {
            return null;
        }

        byte[] buffer = new byte[numBytes];
        if (ReadFile(_hSerialPort, buffer, numBytes, out uint bytesRead, IntPtr.Zero)) {
            return Encoding.ASCII.GetString(buffer, 0, (int)bytesRead);
        }
        return null;
    }

    public byte[] ReadBytes(uint numBytes) {
        if (_hSerialPort == IntPtr.Zero || _hSerialPort == (IntPtr)(-1)) {
            return null;
        }

        byte[] buffer = new byte[numBytes];
        if (ReadFile(_hSerialPort, buffer, numBytes, out uint bytesRead, IntPtr.Zero)) {
            byte[] result = new byte[bytesRead];
            Array.Copy(buffer, result, bytesRead);
            return result;
        }
        return null;
    }

    public bool IsOpen() {
        return _hSerialPort != IntPtr.Zero && _hSerialPort != (IntPtr)(-1);
    }

    public void Dispose() {
        Close();
    }
}
