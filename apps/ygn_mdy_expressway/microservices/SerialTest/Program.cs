// See https://aka.ms/new-console-template for more information
using System.IO.Ports;

Console.WriteLine("Hello, COM Tester!");

SerialPort serialPort = new SerialPort("COM4", 9600);
try {
    serialPort.Open();
    Console.WriteLine("PortOpen");
    Console.ReadLine();
    serialPort.Close();
}
catch(Exception ex) {
    Console.WriteLine(ex.Message);
}
