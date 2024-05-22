using System.Runtime.InteropServices;
using System.Text;

namespace IV.Serial {
    public class TFIController {
        private readonly string _comPortName = "";
        private const string _line1Command = "55FF55FF0004";
        private const string _line2Command = "55FF55FF0005";
        private const string _line3Command = "55FF55FF0006";
        private const string _commandSuffix = "FF28";

        private readonly bool _isWeightLane = false;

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

        public bool DisplayClass(string classNumber) {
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

            bool success= false;

            try {
                success = WriteClassNumber(hSerial, classNumber);
                Thread.Sleep(100);
            }
            catch (Exception ex) {

            }
            finally {

                WinApi.CloseHandle(hSerial);
            }

            return success;
        }

        public bool DisplayTollFare(int tollFare) {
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

            bool success = false;

            try {
                if (_isWeightLane) {
                    success = WriteWeight(hSerial, tollFare);
                }
                else {

                    success = WriteTollFare(hSerial, tollFare);
                }
                Thread.Sleep(100);
            }
            catch (Exception ex) {

            }
            finally {

                WinApi.CloseHandle(hSerial);
            }

            return success;
        }

        public bool DisplyWeight(int weight) {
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

            bool success = false;

            try {
                if (_isWeightLane) {
                    success = WriteTollFare(hSerial, weight);
                }
                Thread.Sleep(100);
            }
            catch (Exception ex) {

            }
            finally {

                WinApi.CloseHandle(hSerial);
            }

            return success;
        }

        private bool WriteClassNumber(IntPtr hSerial, string classNumber) {
            var hex = ConvertStringNumberToAsciiHex(classNumber, 2);
            var messsage = $"{_line1Command}{hex}{_commandSuffix}";
            byte[] buffer = HexStringToByteArray(messsage);

            uint bytesWritten;
            bool success = WinApi.WriteFile(hSerial, buffer, (uint)buffer.Length, out bytesWritten, IntPtr.Zero);

            return success;
        }

        private bool WriteTollFare(IntPtr hSerial, int tollFare) {
            var hex = ConvertNumberToAsciiHex(tollFare, 6);
            var messsage = $"{_line2Command}{hex}{_commandSuffix}";
            byte[] buffer = HexStringToByteArray(messsage);

            uint bytesWritten;
            bool success = WinApi.WriteFile(hSerial, buffer, (uint)buffer.Length, out bytesWritten, IntPtr.Zero);

            return success;
        }

        private bool WriteWeight(IntPtr hSerial, int? weight) {
            if(!weight.HasValue) { 
                return true;
            }
            var hex = ConvertNumberToAsciiHex(weight.Value, 6);
            var messsage = $"{_line3Command}{hex}{_commandSuffix}";
            byte[] buffer = HexStringToByteArray(messsage);

            uint bytesWritten;
            bool success = WinApi.WriteFile(hSerial, buffer, (uint)buffer.Length, out bytesWritten, IntPtr.Zero);

            return success;
        }
    }
}
