using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.DataSyncAgent {
    internal class AppSettings {
        //DB : MySQL, MaraiaDB, SQLite
        public string RemoteOrchestratorUrl { get; set; }
        public string ServerConnectionString { get; set; }
        public string ServerDB { get; set; }
        public string ClientConnectionString { get; set; }
        public string ClientDB { get; set; }
        
        public string Tables { get; set; }
        public int SyncInterval { get; set; }
        public string ServerAddress { get; set; }
    }


}
