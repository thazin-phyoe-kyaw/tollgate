
using IV.BarrierController;
using System;
using System.Management;
using System.Security.Cryptography;
using System.Threading.Channels;

class Program {
    static async Task Main() {

        Console.WriteLine("Searching for COM port with CH340...");
        ConsoleKeyInfo? action = null;
        while (action?.Key != ConsoleKey.Q) {
            string comPortName = FindComPort("CH340");

            if (!string.IsNullOrEmpty(comPortName)) {
                Console.WriteLine($"Found COM port: {comPortName}");

                ExpressWayBarrierControllerWithSerial2 barrier = new(1, 2, comPortName);
                try {
                    barrier.Open();
                    Console.WriteLine($"Barrier Open");

                    Thread.Sleep(2000);

                    barrier.Close();
                    Console.WriteLine($"Barrier Close");
                }
                catch (Exception ex) {
                    Console.WriteLine(ex.Message);
                }
                finally {
                    barrier.Dispose();
                }
            }
            else {
                Console.WriteLine("No COM port containing 'CH340' found.");
            }
            Console.Write("Press Q to quit : ");
            action = Console.ReadKey();
            Console.WriteLine();
        }
    }

    static string FindComPort(string deviceName) {
        using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE Caption LIKE '%(COM%'")) {
            foreach (var queryObj in searcher.Get()) {
                string caption = queryObj["Caption"].ToString();
                if (caption.Contains(deviceName)) {
                    // Extract the COM port name from the caption
                    int startIndex = caption.IndexOf("(COM") + 1;
                    int endIndex = caption.IndexOf(")", startIndex);
                    return caption.Substring(startIndex, endIndex - startIndex);
                }
            }
        }
        return null;
    }
}
