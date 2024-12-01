namespace IV.CouchDbReplicationMonitor {
    public class AppSettings {
        public string CouchDbUri { get; set; }
        public string CouchDbUserName { get; set; }
        public string CouchDbPassword { get; set; }
        public int MonitorIntervalInSec { get; set; }
    }
}
