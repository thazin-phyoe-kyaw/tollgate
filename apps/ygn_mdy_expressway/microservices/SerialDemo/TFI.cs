using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SerialDemo {
    internal class TFI {
        // Method to convert hex string to a byte array
        static byte[] HexStringToByteArray(string hex) {
            int numberChars = hex.Length;
            byte[] bytes = new byte[numberChars / 2];
            for (int i = 0; i < numberChars; i += 2) {
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            }
            return bytes;
        }

        static string AsciiToHex(string asciiString) {
            char[] chars = asciiString.ToCharArray();
            string hex = "";

            foreach (char c in chars) {
                int value = Convert.ToInt32(c);
                hex += String.Format("{0:X2}", value);
            }

            return hex;
        }

        static void Send(byte[] bytesToSend) {
            // Create a new SerialPort object with COM port name
            SerialPort serialPort = new SerialPort("COM4") {
                BaudRate = 9600,
                Parity = Parity.None,
                StopBits = StopBits.One,
                DataBits = 8,
                Handshake = Handshake.None
            };

            try {
                // Open the serial port
                serialPort.Open();

                // Write the byte array to the serial port
                serialPort.Write(bytesToSend, 0, bytesToSend.Length);
                Console.WriteLine("Data sent to serial port.");
            }
            catch (Exception ex) {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally {
                // Close the serial port
                if (serialPort.IsOpen) {
                    serialPort.Close();
                }
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        public static void SendGreen() {
            // Convert the hex string to a byte array
            string hexString = "55FF55FF000101FF28";
            byte[] bytesToSend = HexStringToByteArray(hexString);
            Send(bytesToSend);
        }

        public static void SendRed() {
            string hexString = "55FF55FF000100FF28";
            byte[] bytesToSend = HexStringToByteArray(hexString);
            Send(bytesToSend);
        }

        public static void SendAlarmOn() {
            string hexString = "55FF55FF000301FF28";
            byte[] bytesToSend = HexStringToByteArray(hexString);
            Send(bytesToSend);
        }

        public static void SendAlarmOff() {
            string hexString = "55FF55FF000300FF28";
            byte[] bytesToSend = HexStringToByteArray(hexString);
            Send(bytesToSend);
        }

        public static void SendLine1(string twoNumber) {
            string hexString = $"55FF55FF0004{AsciiToHex(twoNumber)}FF28";
            byte[] bytesToSend = HexStringToByteArray(hexString);
            Send(bytesToSend);
        }

        public static void SendLine2(string sixNumber) {
            string hexString = $"55FF55FF0005{AsciiToHex(sixNumber)}FF28";
            byte[] bytesToSend = HexStringToByteArray(hexString);
            Send(bytesToSend);
        }

        public static void SendLine3(string sixNumber) {
            string hexString = $"55FF55FF0006{sixNumber}FF28";
            byte[] bytesToSend = HexStringToByteArray(hexString);
            Send(bytesToSend);
        }
    }
}
