using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.Serial {
    public static class Utils {
        public static string CheckSum8Modulo256(string hexString) {
            // Convert the hex string to a byte array
            byte[] byteArray = Enumerable.Range(0, hexString.Length / 2)
                                         .Select(x => Convert.ToByte(hexString.Substring(x * 2, 2), 16))
                                         .ToArray();

            // Sum all bytes
            int sum = byteArray.Sum(b => (int)b);

            // Calculate modulo 256 and convert to hex
            string resultHex = (sum % 256).ToString("X2");

            // Append the hex result to the original hex string
            return hexString + resultHex;
        }
    }
}
