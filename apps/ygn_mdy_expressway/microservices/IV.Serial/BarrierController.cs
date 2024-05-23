using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace IV.Serial {
    public class BarrierController {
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

        string _signalOpenBarrierUp = "55560000000101AD";
        string _signalCloseBarrierUp = "55560000000102AE";

        string _signalOpenBarrierDown = "55560000000201AE";
        string _signalCloseBarrierDown = "55560000000202AF";

        private readonly string _comPortName = "";
        public BarrierController(string comPortName) {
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

        private static byte[] HexStringToByteArray(string hex) {
            int NumberChars = hex.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            return bytes;
        }

        private bool SendHexData(string hexData) {
            IntPtr hSerial = CreateFile(_comPortName, GENERIC_READ | GENERIC_WRITE, 0, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

            if (hSerial == IntPtr.Zero) {
                throw new IOException("Unable to open serial port");
            }

            try {

                byte[] buffer = HexStringToByteArray(hexData);
                uint bytesWritten;
                bool success = WriteFile(hSerial, buffer, (uint)buffer.Length, out bytesWritten, IntPtr.Zero);
                return success && bytesWritten == buffer.Length;
            }
            catch {
                return false;
            }
            finally {
                CloseHandle(hSerial);
            }
        }

        public void OpenBarrier() {
            SendHexData(_signalOpenBarrierUp);
            Thread.Sleep(500);
            SendHexData(_signalCloseBarrierUp);
        }

        public void CloseBarrier() {
            SendHexData(_signalOpenBarrierDown);
            Thread.Sleep(500);
            SendHexData(_signalCloseBarrierDown);
        }

        public void VIPOpenBarrier() {
            SendHexData(_signalOpenBarrierUp);
        }

        public void VIPCloseBarrier() {
            SendHexData(_signalCloseBarrierUp);
            Thread.Sleep(300);

            CloseBarrier();
        }
    }
}