using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SerialDemo {
    internal class WeightBridge {
        public static async void Start() {
            // Configure the serial port
            using SerialPort serialPort = new SerialPort("COM3", 9600, Parity.None, 8, StopBits.One);
            serialPort.Encoding = Encoding.ASCII;

            try {
                serialPort.Open();
                Console.WriteLine("Serial port opened.");

                // Start reading continuously
                ReadSerialPort(serialPort);
            }
            catch (Exception ex) {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void ReadSerialPort(SerialPort serialPort) {
            byte[] buffer = new byte[2048];
            string oldResult = "";
            while (true) {
                try {
                    if (serialPort.IsOpen && serialPort.BytesToRead > 0) {
                        int bytesRead = serialPort.BaseStream.Read(buffer, 0, buffer.Length);
                        if (bytesRead > 0) {

                        }
                        string result = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                        if(oldResult != result) {
                            Console.WriteLine($"Received: {result}");
                            oldResult = result;
                        }
                        
                    }
                    else {
                        Task.Delay(100); // Delay to prevent tight loop if no data
                    }
                }
                catch (Exception ex) {
                    Console.WriteLine($"Read error: {ex.Message}");
                    break; // Exit loop on error
                }
            }
        }
    }
}
