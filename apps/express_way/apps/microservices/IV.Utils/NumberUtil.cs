using System;
using System.Linq;

namespace IV.Utils {
    public static class NumberUtil {
        public static string ToMyanmarNumber(this int number) {
            const string mmNumber = "၀၁၂၃၄၅၆၇၈၉";
            var str = string.Join("", number.ToString().ToCharArray().Select(a => mmNumber[a - '0']));
            return str;
        }

        public static string ToMyanmarNumber(this decimal number)
        {
            return ToMyanmarNumber((double)number);
        }

        public static string ToMyanmarNumber(this float number)
        {
            return ToMyanmarNumber((double)number);
        }

        public static string ToMyanmarNumber(this double number)
        {
            var numberStr = number.ToString();
            var numberParts = numberStr.Split('.');
            var integerPart = int.Parse(numberParts[0]);
            if (numberParts.Length == 2)
            {
                var decimalDigit = int.Parse(numberParts[1]);
                if(decimalDigit > 0)
                    return $"{integerPart.ToMyanmarNumber()}.{decimalDigit.ToMyanmarNumber()}";
                else
                    return $"{integerPart.ToMyanmarNumber()}";
            }
            else
            {
                return $"{integerPart.ToMyanmarNumber()}";
            }
        }

        public static int ToNumber(this string myanmarNumber) {
            var arr = myanmarNumber.ToCharArray().Reverse().Select(e => e - '၀').ToList();
            var result = 0;
            var placeValue = 1;
            foreach (var a in arr) {
                result = result + (a * placeValue);
                placeValue *= 10;
            }
            return result;
        }

        public static int GetNearHundred(decimal num)
        {
            return (int)(Math.Round(num / 100m, 0) * 100);
        }

        public static bool IsOdd(this int value)
        {
            return value % 2 != 0;
        }

        public static uint ByteArrayToUInt(byte[] data) {
            uint number;
            if (data.Length == 1)
                number = data[0];
            else if (data.Length == 2)
                number = BitConverter.ToUInt16(data, 0);
            else if (data.Length == 3)
            {
                byte[] data4 = new byte[4];
                Array.Copy(data, data4, 3);
                number = BitConverter.ToUInt32(data4, 0);
            }
            else if (data.Length == 4)
                number = BitConverter.ToUInt32(data, 0);
            else
                number = 0; // or any fallback value

            return number;
        }
    }
}
