using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.NetworkMonitor {
    public class AppSettings {
        public string TollGateCode { get; set; }
        public int MonitorIntervalSec { get; set; }
        public string DbServerUrl { get; set; }
        public string DbCredential { get; set; }

        public string DbUser => DbCredential.Split(':')[0];
        public string DbPassword => DbCredential.Contains(':') ? DbCredential.Split(':')[1] : DbCredential;
    }
}
