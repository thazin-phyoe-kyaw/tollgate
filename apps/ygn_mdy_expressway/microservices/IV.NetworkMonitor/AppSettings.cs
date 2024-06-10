using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.NetworkMonitor {
    public class AppSettings {
        public string TollGateCode { get; set; }
        public int MonitorIntervalMin { get; set; }
        public string DbServer { get; set; }
        public string Secret { get; set; }
    }
}
