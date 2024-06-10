using IV.Serial;
using System.Diagnostics;
using System.Threading.Channels;

namespace IV.SerialRelay {
    public class SerialRelayController : IDisposable {
        private string _comPort;
        private uint _baudRate = 2;
        private int _channelCount = 2;
        private readonly WinApiSerialPort _winApiSerialPort;

        //55560000000101AD
        //55560000000102AE
        private byte[] _commandPrefix = [0x55, 0x56, 0x00, 0x00, 0x00];
        private byte[] _replyPrefix = [0x33, 0x3C, 0x00, 0x00, 0x00];

        public bool IsOpen => _winApiSerialPort.IsOpen;

        public SerialRelayController(string comPort, int baudRate = 9600, int channelCount = 2) { 
            _comPort = comPort;
            _baudRate = (uint)baudRate;
            _channelCount = channelCount;
            _winApiSerialPort = new(_comPort, _baudRate);
        }

        public bool Initialize() {
            return _winApiSerialPort.Open(_comPort, _baudRate);
        }

        public bool Open() {
            return _winApiSerialPort.Open(_comPort, _baudRate);
        }

        public bool Close() {
            _winApiSerialPort.Close();
            return true;
        }

        public RelayStatus OpenChannel(int channel) {
            var ret = SendCommand(channel, "ON");
            return ReadReply(channel, ret);
        }

        public RelayStatus CloseChannel(int channel) {
            var ret = SendCommand(channel, "OFF");
            return ReadReply(channel, ret);
        }

        public RelayStatus ReadChannel(int channel) {
            var ret = SendCommand(channel, "READ");
            return ReadReply(channel, ret);
        }

        private RelayStatus ReadReply(int channel, byte[] ret) {
            if (HasPrefix(ret, _replyPrefix) && ret[5] == channel) {
                if (ret[6] == 0x01) {
                    Debug.WriteLine("Channel " + channel + " is ON");
                    return RelayStatus.Open;
                }
                else {
                    Debug.WriteLine("Channel " + channel + " is OFF");
                    return RelayStatus.Close;
                }
            }
            return RelayStatus.Unknown;
        }

        private byte[] SendCommand(int channel, string relayCommand) {
            var command = GetCommand((byte)channel, relayCommand);
            Debug.WriteLine(ByteArrayToHexString(command));
            var ret = _winApiSerialPort.Write(command);
            if (ret) {
                Thread.Sleep(100);
                var replyData = _winApiSerialPort.ReadBytes(8);
                if (CheckSumUtils.VerifyCheckSum8(replyData)) {
                    Debug.WriteLine(ByteArrayToHexString(replyData));
                }
                else {
                    Debug.WriteLine(ByteArrayToHexString(replyData) + " (Error)");
                }
                return replyData;
            }
            else {
                return [];
            }
        }

        private byte[] GetCommand(byte channel, string relayCommand) {
            byte statusCode = relayCommand.ToUpper() switch {
                "ON" => 0x01,
                "OFF" => 0x02,
                _ => 0x00
            };

            var command = new List<byte>(_commandPrefix) { channel, statusCode };

            var commandWithChecksum = CheckSumUtils.AddChecksum8(command.ToArray());

            return commandWithChecksum;
        }


        private string ByteArrayToHexString(byte[] bytes) {
            return BitConverter.ToString(bytes).Replace("-", "");
        }

        public static bool HasPrefix(byte[] data, byte[] prefix) {
            if (data == null || prefix == null) {
                return false;
            }

            if (data.Length < prefix.Length) {
                return false;
            }

            for (int i = 0; i < prefix.Length; i++) {
                if (data[i] != prefix[i]) {
                    return false;
                }
            }

            return true;
        }

        public void Dispose() {
            Close();
        }
    }
}
