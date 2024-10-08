using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace IV.Serial {
    public static class ComPortUtils {
        public static string FindComPort(string deviceName) {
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
}
