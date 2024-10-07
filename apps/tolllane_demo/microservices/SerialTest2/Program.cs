using System.IO.Ports;
using System.Text;

class Program {
    static void Main(string[] args) {
        // Configure the serial port
        SerialPort serialPort = new SerialPort("COM4", 9600, Parity.None, 8, StopBits.One);

        try {
            // Open the serial port
            serialPort.Open();

            var hexStr = AsciiToHexString("23");

            // Hex string to send
            string hexString = $"55FF55FF0004{hexStr}FF28"; // Represents the string "Hello" in hex
            Console.WriteLine(hexString);

            // Convert the hex string to a byte array
            byte[] bytesToSend = HexStringToByteArray(hexString);

            // Send the byte array to the serial port
            serialPort.Write(bytesToSend, 0, bytesToSend.Length);

            Console.WriteLine("Data sent successfully.");
        }
        catch (Exception ex) {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally {
            // Close the serial port
            if (serialPort.IsOpen) {
                serialPort.Close();
            }
        }
    }

    // Method to convert hex string to byte array
    static byte[] HexStringToByteArray(string hex) {
        int numberChars = hex.Length;
        byte[] bytes = new byte[numberChars / 2];
        for (int i = 0; i < numberChars; i += 2) {
            bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
        }
        return bytes;
    }

    static string AsciiToHexString(string asciiString) {
        StringBuilder hex = new StringBuilder(asciiString.Length * 2);
        foreach (char c in asciiString) {
            hex.AppendFormat("{0:X2}", (int)c);
        }
        return hex.ToString();
    }
}