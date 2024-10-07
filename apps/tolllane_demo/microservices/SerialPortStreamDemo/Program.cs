// See https://aka.ms/new-console-template for more information
using RJCP.IO.Ports;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace SerialPortStreamDemo {
    internal static class Program {
        private static byte[] _commandPrefix = { 0x55, 0x56, 0x00, 0x00, 0x00 };

        [STAThread]
        static void Main() {
            Console.WriteLine("Hello, Serial World!");
            ReadSerial();
        }

        private static void ReadSerial() {
            SerialPortStream serialPortStream = new("COM4", 9600);
            serialPortStream.DataReceived += (sender, e) => {
                Console.WriteLine("Data Received : " + e.EventType);
                byte[] readBuffer = new byte[32];
                var bytesRead = serialPortStream.Read(readBuffer, 0, readBuffer.Length);
                //Console.WriteLine(BitConverter.ToString(readBuffer).Replace("-", " "));
                var readString = ByteArrayToHexString(readBuffer, bytesRead);
                Console.WriteLine(readString);


                Console.WriteLine();
            };
            serialPortStream.OpenDirect();
        }

        private static string ByteArrayToHexString(byte[] byteArray, int? numberOfBytesToDisplay = null) {
            //StringBuilder hexString = new StringBuilder(byteArray.Length * 2);
            //foreach (byte b in byteArray) {
            //    hexString.AppendFormat("{0:X2}", b);
            //}
            //return hexString.ToString();


            if (byteArray == null)
                throw new ArgumentNullException(nameof(byteArray));

            int bytesToDisplay = numberOfBytesToDisplay ?? byteArray.Length;

            if (bytesToDisplay > byteArray.Length)
                bytesToDisplay = byteArray.Length;

            StringBuilder hexString = new StringBuilder(bytesToDisplay * 2);
            for (int i = 0; i < bytesToDisplay; i++) {
                hexString.AppendFormat("{0:X2}", byteArray[i]);
            }

            return hexString.ToString();
        }

        private static void WriteSerial() {
            SerialPortStream serialPortStream = new("COM3", 9600);
            serialPortStream.OpenDirect();

            var isOpen = serialPortStream.IsOpen;
            Console.WriteLine("Is Open : " + isOpen);
            Console.WriteLine();

            //byte[] readBuffer = { 0x55, 0x56, 0x00, 0x00, 0x00, 0x01, 0x00, 0xAC };
            //byte[] openBuffer = { 0x55, 0x56, 0x00, 0x00, 0x00, 0x01, 0x01, 0xAD };
            //byte[] closeBuffer = { 0x55, 0x56, 0x00, 0x00, 0x00, 0x01, 0x02, 0xAE };

            serialPortStream.DataReceived += (sender, e) => {
                Console.WriteLine("Data Received : " + e.EventType);
                byte[] readBuffer = new byte[8];
                var bytesRead = serialPortStream.Read(readBuffer, 0, readBuffer.Length);
                Console.WriteLine(BitConverter.ToString(readBuffer).Replace("-", " "));
                Console.WriteLine();
            };
            DoRelayActions(1, serialPortStream);
            DoRelayActions(2, serialPortStream);


            serialPortStream.Close();

            isOpen = serialPortStream.IsOpen;
            Console.WriteLine("Is Open : " + isOpen);
        }

        private static void DoRelayActions(int channelNo, SerialPortStream serialPortStream) {

            byte[] readBuffer = GetCommand((byte)channelNo, "READ");
            byte[] openBuffer = GetCommand((byte)channelNo, "ON");
            byte[] closeBuffer = GetCommand((byte)channelNo, "OFF");

            Console.WriteLine($"Read Channel {channelNo}");
            serialPortStream.Write(readBuffer, 0, readBuffer.Length);
            Console.WriteLine(BitConverter.ToString(readBuffer).Replace("-", " "));
            Console.WriteLine();
            Thread.Sleep(1000);

            Console.WriteLine($"Open Channel {channelNo}");
            serialPortStream.Write(openBuffer, 0, openBuffer.Length);
            Console.WriteLine(BitConverter.ToString(openBuffer).Replace("-", " "));
            Console.WriteLine();
            Thread.Sleep(1000);

            Console.WriteLine($"Close Channel {channelNo}");
            serialPortStream.Write(closeBuffer, 0, closeBuffer.Length);
            Console.WriteLine(BitConverter.ToString(closeBuffer).Replace("-", " "));
            Console.WriteLine();
            Thread.Sleep(1000);
        }

        private static byte[] GetCommand(byte channelNo, string relayCommand) {
            byte statusCode = relayCommand.ToUpper() switch {
                "ON" => 0x01,
                "OFF" => 0x02,
                _ => 0x00
            };

            var command = new List<byte>(_commandPrefix) { channelNo, statusCode };

            var commandWithChecksum = CheckSumUtils.AddChecksum8(command.ToArray());

            return commandWithChecksum;
        }
    }
}

