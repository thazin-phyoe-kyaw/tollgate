// See https://aka.ms/new-console-template for more information
using SerialPortLib;
using System.IO.Ports;
using System;
using RJCP.IO.Ports;
using System.Text;

public class Program {
    public static void Main() {
        //var serialPort = new SerialPortInput();

        //// Listen to Serial Port events

        //serialPort.ConnectionStatusChanged += delegate (object sender, ConnectionStatusChangedEventArgs args) {
        //    Console.WriteLine("Connected = {0}", args.Connected);
        //};

        //serialPort.MessageReceived += delegate (object sender, MessageReceivedEventArgs args) {
        //    Console.WriteLine("Received message: {0}", BitConverter.ToString(args.Data));
        //};

        //// Set port options
        ////serialPort.SetPort("/dev/ttyUSB0", 115200);
        //serialPort.SetPort("COM3", 9600);

        //// Connect the serial port
        //var connectSuccess = serialPort.Connect();

        //Console.WriteLine("Connection : " +  connectSuccess);

        //// Send a message
        ////var message = System.Text.Encoding.UTF8.GetBytes("Hello World!");
        ////serialPort.SendMessage(message);

        //if (connectSuccess == true) {
        //    serialPort.Disconnect();
        //}

        using (SerialPortStream serialSource = new("COM3")) {
            serialSource.Open();
            Console.WriteLine("Port is open");

            byte[] buffer = HexStringToByteArray("55560000000101AD");
            serialSource.Write(buffer, 0, buffer.Length);
            Thread.Sleep(500);
            buffer = HexStringToByteArray("55560000000201AE");
            serialSource.Write(buffer, 0, buffer.Length);

            //int bytes = serialSource.Read(buffer, 0, buffer.Length);
            //Console.WriteLine($"{bytes} bytes read");

            Thread.Sleep(300);

            buffer = HexStringToByteArray("55560000000201AE");
            serialSource.Write(buffer, 0, buffer.Length);
            Thread.Sleep(500);
            buffer = HexStringToByteArray("55560000000202AF");
            serialSource.Write(buffer, 0, buffer.Length);


            serialSource.Close();
        }
    }

    private static byte[] HexStringToByteArray(string hex) {
        int NumberChars = hex.Length;
        byte[] bytes = new byte[NumberChars / 2];
        for (int i = 0; i < NumberChars; i += 2)
            bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
        return bytes;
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
}
