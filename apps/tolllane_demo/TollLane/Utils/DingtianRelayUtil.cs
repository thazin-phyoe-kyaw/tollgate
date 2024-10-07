
using System.Net.Sockets;
using IV.TGMSDataContext;
namespace TollLane.Utils {
    public class DingTianRelayUtil {
        public static void OnRelay(string ipaddress, int relayNo) {
            OnOffRelay(ipaddress, relayNo.ToString(), true);
        }

        public static void OffRelay(string ipaddress, int relayNo) {
            OnOffRelay(ipaddress, relayNo.ToString(), false);
        }

        public static void OnOffRelay(string ipaddress, string relayNo, bool onOff, int port = 60001) {
            ControlRelay(ipaddress, relayNo, onOff, 0, port);
        }

        public static void ToggleRelayOnOff(string ipaddress, int relayNo, int duration = 3, int port = 60001) {
            ToggleRelay(ipaddress, relayNo, true, duration, port);
        }

        public static async Task ToggleRelayOnOffAsync(string ipaddress, int relayNo, int duration = 3, int port = 60001) {
            await Task.Run(() => {
                try {
                    ToggleRelayOnOff(ipaddress, relayNo, duration, port);
                }
                catch (Exception ex) { };

            });

        }

        public static void ToggleRelayOffOn(string ipaddress, int relayNo, int duration = 3, int port = 60001) {
            ToggleRelay(ipaddress, relayNo, false, duration, port);
        }

        public static void ToggleRelay(string ipaddress, int relayNo, bool onOff, int duration, int port = 60001) {
            ControlRelay(ipaddress, relayNo.ToString(), onOff, duration, port);
        }

        public static void ControlRelay(string ipaddress, string relayNo, bool on, int duration, int port = 60001) {
            try {
                var onOffStatus = on ? "1" : "2";
                var text = $"{onOffStatus}{relayNo}";
                if (duration > 0) {
                    text += $":{duration}";
                }
                TcpClient client = new TcpClient(ipaddress, port);
                Byte[] data = System.Text.Encoding.ASCII.GetBytes(text);
                NetworkStream stream = client.GetStream();
                stream.Write(data, 0, data.Length);
                stream.Close();
                client.Close();
            }
            catch (Exception ex) {
                //
            }
        }
    }
}