using System.Net.Sockets;
using System.Net;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Diagnostics;
using System.Text.Json.Serialization;
using System.Net.Http.Json;
using Newtonsoft.Json;

namespace IV.Time {
    public static class NPTClient {
        private static DateTime GetNetworkTime() {
            // NTP server address
            const string ntpServer = "pool.ntp.org";

            // NTP message size - 16 bytes of the digest (RFC 2030)
            var ntpData = new byte[48];

            // Setting the Leap Indicator, Version Number and Mode values
            ntpData[0] = 0x1B;

            var addresses = Dns.GetHostEntry(ntpServer).AddressList;
            var ipEndPoint = new IPEndPoint(addresses[0], 123);
            using (var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp)) {
                socket.Connect(ipEndPoint);

                // Stops code hang if NTP is blocked
                socket.ReceiveTimeout = 3000;

                socket.Send(ntpData);
                Thread.Sleep(1000);
                socket.Receive(ntpData);
            }

            // Offset to get to the "Transmit Timestamp" field (time at which the reply 
            // departed the server for the client, in 64-bit timestamp format)
            const byte serverReplyTime = 40;

            // Get the seconds part
            ulong intPart = BitConverter.ToUInt32(ntpData, serverReplyTime);

            // Get the seconds fraction
            ulong fractPart = BitConverter.ToUInt32(ntpData, serverReplyTime + 4);

            // Convert From big-endian to little-endian
            intPart = SwapEndianness(intPart);
            fractPart = SwapEndianness(fractPart);

            var milliseconds = (intPart * 1000) + ((fractPart * 1000) / 0x100000000L);

            // UTC time
            var networkDateTime = (new DateTime(1900, 1, 1)).AddMilliseconds((long)milliseconds);

            return networkDateTime;
        }

        private static ServerTimeInfo GetServerTimeInfo() {
            using (var client = new HttpClient()) {
                var response = client.GetStringAsync("http://your-server-address/api/time").Result;
                return System.Text.Json.JsonSerializer.Deserialize<ServerTimeInfo>(response);
            }
        }

        // Convert from big-endian to little-endian
        private static uint SwapEndianness(ulong x) {
            return (uint)(((x & 0x000000ff) << 24) +
                          ((x & 0x0000ff00) << 8) +
                          ((x & 0x00ff0000) >> 8) +
                          ((x & 0xff000000) >> 24));
        }

        private static void SetSystemTime(DateTime serverTime) {
            SYSTEMTIME st = new SYSTEMTIME {
                wYear = (short)serverTime.Year,
                wMonth = (short)serverTime.Month,
                wDay = (short)serverTime.Day,
                wHour = (short)serverTime.Hour,
                wMinute = (short)serverTime.Minute,
                wSecond = (short)serverTime.Second,
                wMilliseconds = (short)serverTime.Millisecond
            };
            SetLocalTime(ref st);
        }

        private static void SetTimeZone(string timeZoneId) {
            // This requires administrative privileges.
            try {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\TimeZoneInformation", true)) {
                    if (key != null) {
                        key.SetValue("TimeZoneKeyName", timeZoneId);
                        key.SetValue("DynamicDaylightTimeDisabled", 0);
                    }
                }
            }
            catch (Exception ex) {
                // Log error
                throw new Exception("Error setting timezone: " + ex.Message);
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SYSTEMTIME {
            public short wYear;
            public short wMonth;
            public short wDayOfWeek;
            public short wDay;
            public short wHour;
            public short wMinute;
            public short wSecond;
            public short wMilliseconds;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetLocalTime(ref SYSTEMTIME st);

        private class ServerTimeInfo {
            public DateTime CurrentTime { get; set; }
            public string TimeZoneId { get; set; }
        }

        public static DateTime? CheckAndSyncTime(string ntpServer = "pool.ntp.org") {
            try {
                var serverTime = GetNetworkTime();
                var localTime = DateTime.UtcNow;
                Debug.WriteLine(serverTime.ToLocalTime().ToString());
                if (Math.Abs((localTime - serverTime).TotalSeconds) > 1) {
                    var newLocalTime = serverTime.ToLocalTime();
                    SetSystemTime(newLocalTime);
                    return newLocalTime;
                }
            }
            catch (Exception ex) {
                // Log the error
            }
            return null;
        }

        public static void CheckAndSyncTimeZone() {
            try {
                var serverTimeInfo = GetServerTimeInfo();
                var localTimeZone = TimeZoneInfo.Local;
                if (localTimeZone.Id != serverTimeInfo.TimeZoneId) {
                    SetTimeZone(serverTimeInfo.TimeZoneId);
                }
            }
            catch (Exception ex) {
                // Log the error
            }
        }

        public static DateTime? GetServerTime(string serverUrl) {
            // Example of getting server time (implement your actual logic here)
            using (var client = new System.Net.Http.HttpClient()) {
                var requestUrl = $"{serverUrl}/api/time";
                var response = client.GetStringAsync(requestUrl).Result;
                dynamic? responseObj = JsonConvert.DeserializeObject(response);
                return responseObj?.time;
            }
        }

        public static DateTime? CheckAndSyncWithServerTime(string serverUrl) {
            try {
                var serverTime = GetServerTime(serverUrl);
                if (serverTime != null) {
                    var localTime = DateTime.UtcNow;
                    Debug.WriteLine(serverTime.Value.ToLocalTime().ToString());
                    if (Math.Abs((localTime - serverTime.Value).TotalSeconds) > 1) {
                        var newLocalTime = serverTime.Value.ToLocalTime();
                        SetSystemTime(newLocalTime);
                        return newLocalTime;
                    }
                }
            }
            catch (Exception ex) {
                // Log the error
            }
            return null;
        }

    }
}
