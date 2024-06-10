// See https://aka.ms/new-console-template for more information
using IV.SerialRelay;
using System.Security.Cryptography;
using System.Threading;

namespace SerialDemo2 {
    internal static class Program {
        private static byte[] _commandPrefix = { 0x55, 0x56, 0x00, 0x00, 0x00 };

        [STAThread]
        static void Main() {
            Console.WriteLine("Hello, World!");

            SerialRelayController serialRelayController = new("COM3", 9600);
            serialRelayController.Initialize();

            var isOpen = serialRelayController.IsOpen;
            Console.WriteLine("Is Open : " + isOpen);
            Console.WriteLine();

            DoRelayActions(1, serialRelayController);
            DoRelayActions(2, serialRelayController);


            serialRelayController.Close();

            isOpen = serialRelayController.IsOpen;
            Console.WriteLine("Is Open : " + isOpen);
        }

        private static void DoRelayActions(int channelNo, SerialRelayController serialRelayController) {

            Console.WriteLine($"Read Channel {channelNo}");
            var status = serialRelayController.ReadChannel(channelNo);
            Console.WriteLine($"Channel {channelNo} : {status}");
            Console.WriteLine();
            Thread.Sleep(1000);

            Console.WriteLine($"Open Channel {channelNo}");
            status = serialRelayController.OpenChannel(channelNo);
            Console.WriteLine($"Channel {channelNo} : {status}");
            Console.WriteLine();
            Thread.Sleep(1000);

            Console.WriteLine($"Close Channel {channelNo}");
            status = serialRelayController.CloseChannel(channelNo);
            Console.WriteLine($"Channel {channelNo} : {status}");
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

