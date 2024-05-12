// See https://aka.ms/new-console-template for more information
using IV.WeightBridge;
using SerialDemo;

class Program {
    static void Main(string[] args) {

        //Console.WriteLine("Hello, World!");
        //Relay.OnOff();

        //TFI.SendGreen();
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

        Func<byte[], bool> customValidation = packet =>
        {
            return packet.Length == 10 && ChecksumIsValid(packet);
        };

        //{2B}{30}{30}{30}{30}{30}{30}{30}{31}{42}
        //{2B}{30}{30}{30}{31}{30}{30}{30}{31}{41}
        var weightBridgeReader = new WeightBridgeReader("COM2", 9600, 0x2b, 10, customValidation);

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
}
