using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace IV.Utils {
    public static class PingUtil
    {
        public static bool CanPing(string hostNameOrAddress)
        {
            bool status = false;
            using (var pingSender = new Ping())
            {
                try {
                    var options = new PingOptions {
                        DontFragment = true
                    };
                    var data = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                    byte[] buffer = Encoding.ASCII.GetBytes(data);
                    int timeout = 120;
                    PingReply reply = pingSender.Send(hostNameOrAddress, timeout, buffer, options);
                    status = reply.Status == IPStatus.Success;
                }
                catch {
                    status = false;
                }
                finally {

                }
            }

            return status;
        }
    }
}
