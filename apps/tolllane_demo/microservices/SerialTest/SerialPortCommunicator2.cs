using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SerialTest {
    public class SerialPortCommunicator2 {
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

        private IntPtr hSerial;
        private bool keepReading;
        private HashSet<string> uniqueData;

        public SerialPortCommunicator2() {
            uniqueData = new HashSet<string>();
        }


        public bool OpenPort(string portName) {
            hSerial = CreateFile(portName, GENERIC_READ | GENERIC_WRITE, 0, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

            if (hSerial == IntPtr.Zero) {
                throw new IOException("Unable to open serial port");
            }

            return true;
        }

        public void ClosePort() {
            if (hSerial != IntPtr.Zero) {
                CloseHandle(hSerial);
                hSerial = IntPtr.Zero;
            }
        }

        public bool SendHexData(string hexData) {
            byte[] buffer = HexStringToByteArray(hexData);
            uint bytesWritten;
            bool success = WriteFile(hSerial, buffer, (uint)buffer.Length, out bytesWritten, IntPtr.Zero);

            return success && bytesWritten == buffer.Length;
        }

        public void StartReading(int bufferSize) {
            keepReading = true;
            Thread readThread = new Thread(() => ReadData1(bufferSize));
            readThread.Start();
        }

        public void StopReading() {
            keepReading = false;
        }

        private void ReadData1(int bufferSize) {
            byte[] buffer = new byte[bufferSize];

            while (keepReading) {
                if (hSerial != IntPtr.Zero) {
                    uint bytesRead;
                    bool success = ReadFile(hSerial, buffer, (uint)buffer.Length, out bytesRead, IntPtr.Zero);

                    if (success && bytesRead > 0) {
                        string receivedData = Encoding.ASCII.GetString(buffer, 0, (int)bytesRead);
                        Console.WriteLine(receivedData);
                    }
                }

                Thread.Sleep(10); // Adjust the sleep duration as needed
            }
        }

        private void ReadData(int bufferSize) {
            byte[] buffer = new byte[bufferSize];
            StringBuilder dataBuilder = new StringBuilder();

            while (keepReading) {
                if (hSerial != IntPtr.Zero) {
                    uint bytesRead;
                    bool success = ReadFile(hSerial, buffer, (uint)buffer.Length, out bytesRead, IntPtr.Zero);

                    if (success && bytesRead > 0) {
                        dataBuilder.Append(Encoding.ASCII.GetString(buffer, 0, (int)bytesRead));
                        string data = dataBuilder.ToString();
                        int packetLength = 10;

                        while (data.Length >= packetLength) {
                            string packet = data.Substring(0, packetLength);
                            data = data.Substring(packetLength);

                            // Remove the checksum (last 3 characters)
                            string cleanedData = packet.Substring(0, 7);

                            if (uniqueData.Add(cleanedData)) {
                                Console.WriteLine(cleanedData);
                            }
                        }

                        dataBuilder.Clear();
                        dataBuilder.Append(data);
                    }
                }

                Thread.Sleep(100); // Adjust the sleep duration as needed
            }
        }

        private static byte[] HexStringToByteArray(string hex) {
            int NumberChars = hex.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            return bytes;
        }
    }
}
