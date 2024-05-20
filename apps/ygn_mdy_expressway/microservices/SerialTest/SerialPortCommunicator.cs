using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SerialTest {
    using System;
    using System.IO;
    using System.Runtime.InteropServices;
    using System.Text;

    public class SerialPortCommunicator {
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

        private static byte[] HexStringToByteArray(string hex) {
            int NumberChars = hex.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            return bytes;
        }

        public bool SendHexData(string portName, string hexData) {
            IntPtr hSerial = CreateFile(portName, GENERIC_READ | GENERIC_WRITE, 0, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

            if (hSerial == IntPtr.Zero) {
                throw new IOException("Unable to open serial port");
            }

            byte[] buffer = HexStringToByteArray(hexData);
            uint bytesWritten;
            bool success = WriteFile(hSerial, buffer, (uint)buffer.Length, out bytesWritten, IntPtr.Zero);

            CloseHandle(hSerial);

            return success && bytesWritten == buffer.Length;
        }

        public string ReadData(string portName, int bufferSize) {
            IntPtr hSerial = CreateFile(portName, GENERIC_READ | GENERIC_WRITE, 0, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

            if (hSerial == IntPtr.Zero) {
                throw new IOException("Unable to open serial port");
            }

            byte[] buffer = new byte[bufferSize];
            uint bytesRead;
            bool success = ReadFile(hSerial, buffer, (uint)buffer.Length, out bytesRead, IntPtr.Zero);

            CloseHandle(hSerial);

            if (success && bytesRead > 0) {
                return Encoding.ASCII.GetString(buffer, 0, (int)bytesRead);
            }

            return null;
        }
    }

    //public class Program {
    //    public static void Main() {
    //        SerialPortCommunicator communicator = new SerialPortCommunicator();
    //        string portName = @"\\.\COM4";  // Adjust the COM port as needed
    //        string hexData = "48656C6C6F2053657269616C20506F7274";  // Hex for "Hello Serial Port"

    //        try {
    //            bool success = communicator.SendHexData(portName, hexData);
    //            Console.WriteLine(success ? "Hex data sent successfully." : "Failed to send hex data.");
    //        }
    //        catch (Exception ex) {
    //            Console.WriteLine("Error: " + ex.Message);
    //        }
    //    }
    //}

}
