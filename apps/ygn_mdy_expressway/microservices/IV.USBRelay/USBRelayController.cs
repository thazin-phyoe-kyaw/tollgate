
using IV.USBRelay.RelayLib;

namespace IV.USBRelay {
    public class USBRelayController {
        //private readonly RelaysEnumerator _relaysEnumerator = new RelaysEnumerator();
        private Relay? _relay;

        private string _usbRelayId = "BITFT";
        private string _hidProductName = "USBRelay2";

        public USBRelayController(string usbRelayId, string hidProductName) {
            if (!string.IsNullOrWhiteSpace(usbRelayId)) {
                _usbRelayId = usbRelayId;
            }
            if (!string.IsNullOrWhiteSpace(hidProductName)) {
                _hidProductName = hidProductName;
            }
        }

        public void Close() {
            if (_relay != null) {
                if (_relay.IsOpened) {
                    _relay.Close();
                }
            }
        }

        public void Initialize() {
            var relaysEnumerator = new RelaysEnumerator();
            var items = relaysEnumerator.CollectInfo()
                .Select(x => new RelayItem(x))
                .ToArray();

            var relayItem = items.FirstOrDefault(item => item.RelayInfo.Id == _usbRelayId && item.RelayInfo.HidInfo.Product == _hidProductName);
            if (relayItem != null) {
                _relay = new Relay(relayItem.RelayInfo);
                if (!_relay.IsOpened) {
                    _relay.Open();
                }
            }
        }

        public void OpenChannel(int channelNo) {
            if (_relay != null && !_relay.ReadChannel(channelNo) && channelNo <= _relay.ChannelsCount) {
                _relay.WriteChannel(channelNo, true);
            }
        }

        public void CloseChannel(int channelNo) {
            if (_relay != null && _relay.ReadChannel(channelNo) && channelNo <= _relay.ChannelsCount) {
                _relay.WriteChannel(channelNo, false);
            }
        }
    }
}
