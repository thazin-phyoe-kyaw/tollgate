// See https://aka.ms/new-console-template for more information
using IV.WeightBridge;
using SerialDemo;
using System.IO.Ports;
using System.Management;

class Program {
    static void Main(string[] args) {

        //Console.WriteLine("Hello, World!");
        //Relay.OnOff();

        //COMTest();

        //TFI.SendLine2("000023");
        //Thread.Sleep(1000);

        //TFI.SendGreen();
        //Thread.Sleep(1000);

        //TFI.SendAlarmOn();
        //Thread.Sleep(1000);

        //TFI.SendAlarmOff();
        //Thread.Sleep(1000);

        //TFI.SendLine1("01");
        //Thread.Sleep(1000);

        ////TFI.SendLine2("003000");
        //Thread.Sleep(1000);

        ////TFI.SendLine3("004000");
        //Thread.Sleep(1000);

        //WeightBridge.Start();

        //GetComPortInfo();
        //GetComPorts();
        //return;

        Func<byte[], bool> customValidation = packet =>
        {
            return packet.Length == 10 && ChecksumIsValid(packet);
        };

        //{2B}{30}{30}{30}{30}{30}{30}{30}{31}{42}
        //{2B}{30}{30}{30}{31}{30}{30}{30}{31}{41}
        var weightBridgeReader = new WeightBridgeReader("COM4", 9600, 0x2b, 10, customValidation);

        var subscription = weightBridgeReader.GetWeightDataObservable().Subscribe(packet =>
        {
            Console.WriteLine("Received weight data: " + BitConverter.ToString(packet));
        });

        Console.ReadLine();

        // To clean up
        subscription.Dispose();
        weightBridgeReader.Dispose();
    }

    private static bool ChecksumIsValid(byte[] packet) {
        return true;
    }

    private static void GetComPortInfo() {
        //ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_SerialPort");

        //foreach (ManagementObject queryObj in searcher.Get()) {
        //    Console.WriteLine("-----------------------------------");
        //    Console.WriteLine("Name: {0}", queryObj["Name"]);
        //    Console.WriteLine("Description: {0}", queryObj["Description"]);
        //    Console.WriteLine("DeviceID: {0}", queryObj["DeviceID"]);
        //    Console.WriteLine("PNPDeviceID: {0}", queryObj["PNPDeviceID"]);
        //    Console.WriteLine("Status: {0}", queryObj["Status"]);
        //}

        ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE Name LIKE '%(COM%'");

        foreach (ManagementObject queryObj in searcher.Get()) {
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Name: {0}", queryObj["Name"]);
            Console.WriteLine("Description: {0}", queryObj["Description"]);
            Console.WriteLine("DeviceID: {0}", queryObj["DeviceID"]);
            Console.WriteLine("PNPDeviceID: {0}", queryObj["PNPDeviceID"]);
            Console.WriteLine("Status: {0}", queryObj["Status"]);
        }

        Console.WriteLine("------end------");
        Console.ReadLine();

    }

    private static void GetComPorts() {
        string[] ports = SerialPort.GetPortNames();

        Console.WriteLine("Available COM ports:");
        foreach (string port in ports) {
            Console.WriteLine(port);
        }

        Console.ReadLine();
    }

    static void COMTest() {
        try {
            using (SerialPort serialPort = new SerialPort("COM4")) {
                serialPort.BaudRate = 9600;
                serialPort.Parity = Parity.None;
                serialPort.StopBits = StopBits.One;
                serialPort.DataBits = 8;
                serialPort.Handshake = Handshake.None;

                serialPort.Open();
                Console.WriteLine("Port opened successfully.");

                // Add your read/write code here

                serialPort.Close();
                Console.WriteLine("Port closed successfully.");
            }
        }
        catch (UnauthorizedAccessException ex) {
            Console.WriteLine("UnauthorizedAccessException: " + ex.Message);
        }
        catch (IOException ex) {
            Console.WriteLine("IOException: " + ex.Message);
        }
        catch (InvalidOperationException ex) {
            Console.WriteLine("InvalidOperationException: " + ex.Message);
        }
        catch (Exception ex) {
            Console.WriteLine("Exception: " + ex.Message);
        }
    }
}
