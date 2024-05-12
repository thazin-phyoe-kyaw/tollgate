using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SerialDemo {
    internal class Relay {
        public static void OnOff() {
            // Create a new SerialPort object with COM port name
            SerialPort serialPort = new SerialPort("COM1");

            try {
                // Open the serial port
                serialPort.Open();

                // Set the RTS control signal to high to turn on the relay
                serialPort.RtsEnable = true;
                Console.WriteLine("Relay is ON");

                // Wait for 5 seconds
                System.Threading.Thread.Sleep(5000);

                // Set the RTS control signal to low to turn off the relay
                serialPort.RtsEnable = false;
                Console.WriteLine("Relay is OFF");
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
    }
}
