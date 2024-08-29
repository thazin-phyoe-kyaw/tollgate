using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.BarrierController {
    public class BarrierConfig {
        public BarrierControllerType ControllerType { get; set; }
        public string ComPortName { get; set; }
        public string Ip { get; set; }
        public int Port { get; set; }
        public int OpenRelayNo { get; set; }
        public int CloseRelayNo { get; set; }

        public string HidProductName { get; set; }
        public string UsbRelayId { get; set; }
    }
}
