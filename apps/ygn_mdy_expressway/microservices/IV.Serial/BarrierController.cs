using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace IV.Serial {
    public class BarrierController {
        string _signalOpenBarrierUp = "55560000000101AD";
        string _signalCloseBarrierUp = "55560000000102AE";

        string _signalOpenBarrierDown = "55560000000201AE";
        string _signalCloseBarrierDown = "55560000000202AF";

        private readonly string _comPortName = "";
        public BarrierController(string comPortName) {
            _comPortName = @"\\.\" + comPortName.ToUpper();
        }

        private static byte[] HexStringToByteArray(string hex) {
            int NumberChars = hex.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            return bytes;
        }

        private bool SendHexData(string hexData) {
            IntPtr hSerial = WinApi.CreateFile(_comPortName, WinApi.GENERIC_READ | WinApi.GENERIC_WRITE, 0, IntPtr.Zero, WinApi.OPEN_EXISTING, 0, IntPtr.Zero);

            if (hSerial == IntPtr.Zero) {
                throw new IOException("Unable to open serial port");
            }

            // Configure the serial port
            WinApi.DCB dcbSerialParams = new WinApi.DCB();
            dcbSerialParams.DCBlength = (uint)Marshal.SizeOf(dcbSerialParams);

            if (!WinApi.GetCommState(hSerial, ref dcbSerialParams)) {
                Console.WriteLine("Error getting serial port state");
                return false;
            }

            dcbSerialParams.BaudRate = 9600;
            dcbSerialParams.ByteSize = 8;
            dcbSerialParams.StopBits = 1; // ONESTOPBIT
            dcbSerialParams.Parity = 0;   // NOPARITY

            if (!WinApi.SetCommState(hSerial, ref dcbSerialParams)) {
                Console.WriteLine("Error setting serial port state");
                return false;
            }

            try {

                byte[] buffer = HexStringToByteArray(hexData);
                uint bytesWritten;
                bool success = WinApi.WriteFile(hSerial, buffer, (uint)buffer.Length, out bytesWritten, IntPtr.Zero);
                return success && bytesWritten == buffer.Length;
            }
            catch {
                return false;
            }
            finally {
                WinApi.CloseHandle(hSerial);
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
