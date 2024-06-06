// See https://aka.ms/new-console-template for more information
using RJCP.IO.Ports;
using System.Security.Cryptography;
using System.Threading;

Console.WriteLine("Hello, World!");

SerialPortStream serialPortStream = new("COM3", 9600);
serialPortStream.OpenDirect();

var isOpen = serialPortStream.IsOpen;
Console.WriteLine("Is Open : " + isOpen);
Console.WriteLine();

byte[] readBuffer =  { 0x55, 0x56, 0x00, 0x00, 0x00, 0x01, 0x00, 0xAC };
byte[] openBuffer =  { 0x55, 0x56, 0x00, 0x00, 0x00, 0x01, 0x01, 0xAD };
byte[] closeBuffer = { 0x55, 0x56, 0x00, 0x00, 0x00, 0x01, 0x02, 0xAE };

serialPortStream.DataReceived += (sender, e) => {
    Console.WriteLine("Data Received : " + e.EventType);
    byte[] readBuffer = new byte[8];
    var bytesRead = serialPortStream.Read(readBuffer, 0, readBuffer.Length);
    Console.WriteLine(BitConverter.ToString(readBuffer).Replace("-", " "));
    Console.WriteLine();
};

Console.WriteLine("Read Channel 1");
serialPortStream.Write(readBuffer, 0, readBuffer.Length);
Console.WriteLine(BitConverter.ToString(readBuffer).Replace("-", " "));
Console.WriteLine();
Thread.Sleep(1000);

Console.WriteLine("Open Channel 1");
serialPortStream.Write(openBuffer, 0, openBuffer.Length);
Console.WriteLine(BitConverter.ToString(openBuffer).Replace("-", " "));
Console.WriteLine();
Thread.Sleep(1000);

Console.WriteLine("Close Channel 1");
serialPortStream.Write(closeBuffer, 0, closeBuffer.Length);
Console.WriteLine(BitConverter.ToString(closeBuffer).Replace("-", " "));
Console.WriteLine();
Thread.Sleep(1000);

//byte[] readBuffer = new byte[128];
//var bytesRead = serialPortStream.Read(readBuffer, 0, readBuffer.Length);

//var reply = BitConverter.ToString(rcvbuf).Replace("-", "");
//Console.WriteLine(reply);

//Console.ReadLine();

serialPortStream.Close();

isOpen = serialPortStream.IsOpen;
Console.WriteLine("Is Open : " + isOpen);

