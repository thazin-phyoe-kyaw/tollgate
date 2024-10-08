using Microsoft.Extensions.Logging;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;

namespace IV.Dingtian {
    public class DingtianController {

        public const string _relayON = "ON";
        public const string _relayOFF = "OFF";
        //private readonly ILogger _logger;
        TcpClient _client = new TcpClient();

        public string IPAddress { get;} = "192.168.1.100";
        public int Port { get; } = 60001;

        public DingtianController(string ipaddress, int port = 60001) {
            //_logger = logger;
            IPAddress = ipaddress;
            Port = port;

            Initialize();
        }

        private void Initialize() {
            if (!_client.Connected && IsIpAddressActive(IPAddress)) {
                _client = new TcpClient(IPAddress, Port);
            }
        }

        public bool SendTcpPacket(int relaynumber, RelayStatus status) {
            Initialize();

            if (!_client.Connected) {
                return false;
            }
            try {
                
                //using (TcpClient client = new TcpClient(IPAddress, Port))
                using (NetworkStream stream = _client.GetStream()) {
                    string text = GetCommandText(relaynumber.ToString(), status);
                    if (text == null) {
                        //_logger.LogWarning("Invalid relay number {RelayNumber} or status {Status}.", relaynumber, status);
                        return false;
                    }

                    byte[] data = Encoding.ASCII.GetBytes(text);
                    stream.Write(data, 0, data.Length);
                }
                return true;
            }
            catch (Exception ex) {
                //_logger.LogError(ex, "Failed to connect to relay board at {IPAddress}.", IPAddress);
                return false;
            }
        }

        private string GetCommandText(string relaynumber, RelayStatus status) {
            var relayCommands = new Dictionary<string, (string on, string off)>()
            {
            { "1", ("11", "21") },
            { "2", ("12", "22") },
            { "3", ("13", "23") },
            { "4", ("14", "24") },
            { "5", ("15", "25") },
            { "6", ("16", "26") },
            { "7", ("17", "27") },
            { "8", ("18", "28") }
        };

            if (relayCommands.TryGetValue(relaynumber, out var commands)) {
                return status == RelayStatus.ON ? commands.on : commands.off;
            }
            return null;
        }

        public string[] GetStatus() {
            Initialize();

            if (!_client.Connected) {
                return Array.Empty<string>();
            }

            var response = new List<string>();
            try {
                //using (TcpClient client = new TcpClient(IPAddress, Port))
                using (NetworkStream stream = _client.GetStream()) {
                    byte[] data = Encoding.ASCII.GetBytes("00");
                    stream.Write(data, 0, data.Length);
                    data = new byte[256];

                    int bytes = stream.Read(data, 0, data.Length);
                    string responseData = Encoding.ASCII.GetString(data, 0, bytes);

                    for (int i = 0; i < responseData.Length && i < 8; i++) {
                        response.Add(responseData[i] == '1' ? RelayStatus.ON.ToString() : RelayStatus.OFF.ToString());
                    }
                }
            }
            catch (Exception ex) {
                //_logger.LogError(ex, "Fail to connect to relay board at {IPAddress}.", IPAddress);
                return Array.Empty<string>();
            }

            return response.ToArray();
        }

        static bool IsIpAddressActive(string ipAddress) {
            using (Ping ping = new Ping()) {
                try {
                    PingReply reply = ping.Send(ipAddress, 1000); // Timeout set to 1000 ms
                    return reply.Status == IPStatus.Success;
                }
                catch (PingException) {
                    // Handle ping exceptions (e.g., network errors)
                    return false;
                }
            }
        }
    }
}
