// See https://aka.ms/new-console-template for more information
using SerialTest;
using System.IO.Ports;

class Program {
    static void Main(string[] args) {

        Console.WriteLine("Hello, COM Tester!");

        //SerialPort serialPort = new SerialPort("COM4", 9600);
        //try {
        //    serialPort.Open();
        //    Console.WriteLine("PortOpen");
        //    Console.ReadLine();
        //    serialPort.Close();
        //}
        //catch(Exception ex) {
        //    Console.WriteLine(ex.Message);
        //}

        //var tfi = new TFIController("COM3");
        //tfi.DisplayClass("18");

        //var sp = new SerialPort("COM3");



        //SerialPortCommunicator communicator = new SerialPortCommunicator();
        //string portName = @"\\.\COM3";  // Adjust the COM port as needed

        //string numberStr = AsciiToHex("15");
        //must display full digits with leading zeros
        //string hexData = $"55FF55FF0004{numberStr}FF28";  // Hex for "Hello Serial Port"
        //string hexData = "31";

        //normal open - B-Up - open, 500ms, close
        //normal close - B-Down - open, 500ms, close

        //VIP open - B-Up - open
        //VIP close - B-Up - close, B-Down - open, 500ms, close

        string signalopenBU = "55560000000101AD";
        string signalcloseBU = "55560000000102AE";

        string signalopenBD = "55560000000201AE";
        string signalcloseBD = "55560000000202AF";

        //try {
        //    //bool success = communicator.SendHexData(portName, hexData);
        //    //Console.WriteLine(success ? "Hex data sent successfully." : "Failed to send hex data.");

        //    bool success2 = communicator.SendHexData(portName, signalopenBU);
        //    Console.WriteLine(success2 ? "Hex data sent successfully." : "Failed to send hex data.");
        //    Thread.Sleep(500);

        //    bool success3 = communicator.SendHexData(portName, signalcloseBU);
        //    Console.WriteLine(success3 ? "Hex data sent successfully." : "Failed to send hex data.");
        //}
        //catch (Exception ex) {
        //    Console.WriteLine("Error: " + ex.Message);
        //}
        //return;

        //var bc = new BarrierController("COM3");
        //bc.OpenBarrier();
        //return;

        var tfi = new TFIController("COM4", true);
        //tfi.DisplayClass("34");
        tfi.DisplyWeight(234561);
        return;

        //SerialPortCommunicator2 communicator = new SerialPortCommunicator2();
        //string portName = @"\\.\COM4";  // Adjust the COM port as needed
        //string hexData = "48656C6C6F2053657269616C20506F7274";  // Hex fo


        //try {
        //    // Open the serial port
        //    communicator.OpenPort(portName);

        //    // Start reading data
        //    communicator.StartReading(256);  // Adjust buffer size as needed

        //    // Send data
        //    //bool success = communicator.SendHexData(hexData);
        //    //Console.WriteLine(success ? "Hex data sent successfully." : "Failed to send hex data.");

        //    // Keep the main thread alive while reading
        //    Console.WriteLine("Press Enter to stop reading...");
        //    Console.ReadLine();

        //    // Stop reading and close the port
        //    communicator.StopReading();
        //    communicator.ClosePort();
        //}
        //catch (Exception ex) {
        //    Console.WriteLine("Error: " + ex.Message);
        //}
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
}



