using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace IV.Serial {
    public class TFIController {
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
        public struct DCB
        {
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
        public struct COMMTIMEOUTS
        {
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

        private readonly string _comPortName = "";
        private const string _line1Command = "55FF55FF0004";
        private const string _line2Command = "55FF55FF0005";
        private const string _line3Command = "55FF55FF0006";
        private const string _commandSuffix = "FF28";

        private readonly bool _isWeightLane = false;
        private IntPtr _hSerial;

        public TFIController(string comPortName, bool isWeightLane = false) {
            _comPortName = @"\\.\" + comPortName.ToUpper();
            _isWeightLane = isWeightLane;
        }

        private static byte[] HexStringToByteArray(string hex) {
            int NumberChars = hex.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            return bytes;
        }

        private static string ConvertNumberToAsciiHex(int number, int totalLength = 0) {
            // Convert the number to its ASCII string representation
            string asciiString = number.ToString();

            // Add leading zeros to the ASCII string if necessary
            if (totalLength > 0) {
                asciiString = asciiString.PadLeft(totalLength, '0');
            }

            // Convert each ASCII character to its hex value
            StringBuilder hexBuilder = new StringBuilder();
            foreach (char c in asciiString) {
                hexBuilder.Append(((int)c).ToString("X2"));
            }

            return hexBuilder.ToString();
        }

        private static string ConvertStringNumberToAsciiHex(string asciiString, int totalLength = 0) {
            // Add leading zeros to the ASCII string if necessary
            if (totalLength > 0) {
                asciiString = asciiString.PadLeft(totalLength, '0');
            }

            // Convert each ASCII character to its hex value
            StringBuilder hexBuilder = new StringBuilder();
            foreach (char c in asciiString) {
                hexBuilder.Append(((int)c).ToString("X2"));
            }

            return hexBuilder.ToString();
        }

        public bool OpenPort() {
            _hSerial = CreateFile(_comPortName, GENERIC_READ | GENERIC_WRITE, 0, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

            if (_hSerial == IntPtr.Zero) {
                throw new IOException("Unable to open serial port");
            }

            ConfigureSerialPort(_hSerial);

            return true;
        }

        public void ClosePort() {
            if (_hSerial != IntPtr.Zero) {
                CloseHandle(_hSerial);
                _hSerial = IntPtr.Zero;
            }
        }

        public void Initialize() {
            try {
                OpenPort();
                Thread.Sleep(300);
            }
            catch {

            }
            finally {
                ClosePort();
            }
        }

        private void ConfigureSerialPort(IntPtr hSerial) {
            // Configure the serial port
            DCB dcbSerialParams = new DCB();
            dcbSerialParams.DCBlength = (uint)Marshal.SizeOf(dcbSerialParams);

            if (!GetCommState(hSerial, ref dcbSerialParams))
            {
                Console.WriteLine("Error getting serial port state");
                return false;
            }

            dcbSerialParams.BaudRate = 9600;
            dcbSerialParams.ByteSize = 8;
            dcbSerialParams.StopBits = 1; // ONESTOPBIT
            dcbSerialParams.Parity = 0;   // NOPARITY

            if (!SetCommState(hSerial, ref dcbSerialParams))
            {
                Console.WriteLine("Error setting serial port state");
                return false;
            }
        }

        public bool Display(string classNumber, int tollFare, int? weight) {
            IntPtr hSerial = CreateFile(_comPortName, GENERIC_READ | GENERIC_WRITE, 0, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

            if (hSerial == IntPtr.Zero) {
                throw new IOException("Unable to open serial port");
            }

            bool success1 = false, success2 = false, success3 = false;

            try {
                success1 = WriteClassNumber(hSerial, classNumber);
                Thread.Sleep(100);

                success2 = WriteTollFare(hSerial, tollFare);
                Thread.Sleep(100);

                if (weight.HasValue) {
                    success3 = WriteWeight(hSerial, weight);
                    Thread.Sleep(100);
                }
            }
            catch (Exception ex) {

            }
            finally {

                CloseHandle(hSerial);
            }

            return success1 && success2 && success3;
        }

        public bool DisplayClass(string classNumber) {
            IntPtr hSerial = CreateFile(_comPortName, GENERIC_READ | GENERIC_WRITE, 0, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

            if (hSerial == IntPtr.Zero) {
                throw new IOException("Unable to open serial port");
            }

            bool success1 = false, success2 = false, success3 = false;

            try {
                success1 = WriteClassNumber(hSerial, classNumber);
                Thread.Sleep(100);
            }
            catch (Exception ex) {

            }
            finally {

                CloseHandle(hSerial);
            }

            return success1 && success2 && success3;
        }

        public bool DisplayTollFare(int tollFare) {
            IntPtr hSerial = CreateFile(_comPortName, GENERIC_READ | GENERIC_WRITE, 0, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

            if (hSerial == IntPtr.Zero) {
                throw new IOException("Unable to open serial port");
            }

            bool success1 = false, success2 = false, success3 = false;

            try {
                if (_isWeightLane) {
                    success1 = WriteWeight(hSerial, tollFare);
                }
                else {

                    success1 = WriteTollFare(hSerial, tollFare);
                }
                Thread.Sleep(100);
            }
            catch (Exception ex) {

            }
            finally {

                CloseHandle(hSerial);
            }

            return success1 && success2 && success3;
        }

        public bool DisplyWeight(int weight) {
            IntPtr hSerial = CreateFile(_comPortName, GENERIC_READ | GENERIC_WRITE, 0, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

            if (hSerial == IntPtr.Zero) {
                throw new IOException("Unable to open serial port");
            }

            bool success1 = false, success2 = false, success3 = false;

            try {
                if (_isWeightLane) {
                    success1 = WriteTollFare(hSerial, weight);
                }
                //else {
                //    success1 = WriteWeight(hSerial, weight);
                //}
                Thread.Sleep(100);
            }
            catch (Exception ex) {

            }
            finally {

                CloseHandle(hSerial);
            }

            return success1 && success2 && success3;
        }

        private bool WriteClassNumber(IntPtr hSerial, string classNumber) {
            var hex = ConvertStringNumberToAsciiHex(classNumber, 2);
            var messsage = $"{_line1Command}{hex}{_commandSuffix}";
            byte[] buffer = HexStringToByteArray(messsage);

            uint bytesWritten;
            bool success = WriteFile(hSerial, buffer, (uint)buffer.Length, out bytesWritten, IntPtr.Zero);

            return success;
        }

        private bool WriteTollFare(IntPtr hSerial, int tollFare) {
            var hex = ConvertNumberToAsciiHex(tollFare, 6);
            var messsage = $"{_line2Command}{hex}{_commandSuffix}";
            byte[] buffer = HexStringToByteArray(messsage);

            uint bytesWritten;
            bool success = WriteFile(hSerial, buffer, (uint)buffer.Length, out bytesWritten, IntPtr.Zero);

            return success;
        }

        private bool WriteWeight(IntPtr hSerial, int? weight) {
            if (!weight.HasValue) {
                return true;
            }
            var hex = ConvertNumberToAsciiHex(weight.Value, 6);
            var messsage = $"{_line3Command}{hex}{_commandSuffix}";
            byte[] buffer = HexStringToByteArray(messsage);

            uint bytesWritten;
            bool success = WriteFile(hSerial, buffer, (uint)buffer.Length, out bytesWritten, IntPtr.Zero);

            return success;
        }
    }
}