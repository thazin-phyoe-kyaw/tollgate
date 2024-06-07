using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SerialPortStreamDemo {
    public class CheckSumUtils {
        public static byte CalculateCheckSum8(byte[] data) {
            int sum = 0;
            foreach (byte b in data) {
                sum += b;
            }
            return (byte)(sum % 256);
        }

        public static byte[] AddChecksum8(byte[] data) {
            // Calculate the checksum for the given data
            byte checksum = CalculateCheckSum8(data);

            // Create a new array with an additional byte for the checksum
            byte[] dataWithChecksum = new byte[data.Length + 1];

            // Copy the original data to the new array
            Array.Copy(data, dataWithChecksum, data.Length);

            // Append the checksum as the last byte
            dataWithChecksum[data.Length] = checksum;

            return dataWithChecksum;
        }

        public static bool VerifyCheckSum8(byte[] data) {
            if (data == null || data.Length < 2) {
                // Data is null or too short to contain a checksum
                return false;
            }

            // Extract the checksum from the last byte
            byte expectedCheckSum = data[^1];

            // Calculate the checksum for the data excluding the last byte
            byte[] dataWithoutChecksum = new byte[data.Length - 1];
            Array.Copy(data, dataWithoutChecksum, data.Length - 1);

            byte calculatedCheckSum = CalculateCheckSum8(dataWithoutChecksum);

            // Compare the calculated checksum with the expected checksum
            return calculatedCheckSum == expectedCheckSum;
        }
    }
}
