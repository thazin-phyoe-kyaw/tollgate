using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkMonitor {
    public class AppSettings {
        public string TollGateCode { get; set; }
        public int MonitorIntervalSec { get; set; }
        public string DbServerUrl { get; set; }
        public string DbCredential { get; set; }
    }
}
