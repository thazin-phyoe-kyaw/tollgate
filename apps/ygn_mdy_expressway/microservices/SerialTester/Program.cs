using IV.SerialController;
using System;
using System.Text;
using System.Threading;

public class Program {
    private static WinApiSerialPort _serialPort;
    private static Timer _checkPortTimer;

    private const string _line1Command = "55FF55FF0004";
    private const string _line2Command = "55FF55FF0005";
    private const string _line3Command = "55FF55FF0006";
    private const string _commandSuffix = "FF28";


    private static void PortTesting1() {
        var serialPort = new WinApiSerialPort2();

        if (serialPort.Open("COM3", 9600)) {
            Console.WriteLine("Serial port opened successfully.");
            // Perform application tasks...
        }
        else {
            Console.WriteLine("Failed to open serial port.");
        }

        // Make sure to close the serial port when done
        serialPort.Dispose();
    }

    private static void PortTesting2() {
        _serialPort = new WinApiSerialPort();



        if (OpenSerialPort()) {
            Console.WriteLine("Serial port opened successfully.");

            // Set up a timer to periodically check the port status
            _checkPortTimer = new Timer(CheckPortStatus, null, 0, 5000); // Check every 5 seconds

            // Perform application tasks...
            // For example, periodically send and receive data
            int classNum = 1;
            while (true) {
                // Send data
                //byte[] dataToSend = new byte[] { 0x01, 0x02, 0x03, 0x04 };
                byte[] dataToSend = GetClassNumber(classNum);
                SendData(dataToSend);

                // Receive data
                byte[] receivedData = ReceiveData(100);
                if (receivedData != null) {
                    Console.WriteLine($"Received data: {BitConverter.ToString(receivedData)}");
                }

                Thread.Sleep(1000); // Wait for 2 seconds before the next operation
            }
        }
        else {
            Console.WriteLine("Failed to open serial port.");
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

    private static byte[] GetClassNumber(int classNumber) {
        var hex = ConvertStringNumberToAsciiHex(classNumber.ToString(), 2);
        var messsage = $"{_line1Command}{hex}{_commandSuffix}";
        byte[] buffer = HexStringToByteArray(messsage);

        return buffer;
    }

    public static void Main() {

        PortTesting1();

        
    }

    private static bool OpenSerialPort() {
        if (_serialPort.Open("COM4", 9600)) {
            return true;
        }
        return false;
    }

    private static void CheckPortStatus(object state) {
        if (!_serialPort.IsOpen()) {
            Console.WriteLine("Serial port is closed. Attempting to reopen...");
            if (OpenSerialPort()) {
                Console.WriteLine("Serial port reopened successfully.");
            }
            else {
                Console.WriteLine("Failed to reopen serial port.");
            }
        }
    }

    private static void SendData(byte[] data) {
        if (_serialPort.Write(data)) {
            Console.WriteLine("Data written to the serial port.");
        }
        else {
            Console.WriteLine("Failed to write data to the serial port.");
        }
    }

    private static byte[] ReceiveData(uint numBytes) {
        return _serialPort.ReadBytes(numBytes);
    }
}
