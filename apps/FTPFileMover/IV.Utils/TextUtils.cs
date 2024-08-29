using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace IV.Utils {
    public class TextUtils {
        public static bool isText(byte[] array) {
            var isText = false;
            try {
                var str = Encoding.ASCII.GetString(array);
                var isAscii = Regex.IsMatch(str, @"^[\x20-\x7E]+$");
                isText = isAscii;
            } catch {
                isText = false;
            }
            return isText;
        }
    }
}
