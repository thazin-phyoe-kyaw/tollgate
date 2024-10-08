using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.TimeSyncServer {
    internal class AppSettings {
        public string NTPServer { get; set; }
        public int TimeSyncIntervalMin { get; set; }
        public int TimeZoneSyncIntervalHour { get; set; }
        public string HostUrl { get; set; }
    }
}
