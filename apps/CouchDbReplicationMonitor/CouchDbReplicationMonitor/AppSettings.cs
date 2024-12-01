namespace IV.CouchDbReplicationMonitor {
    public class AppSettings {
        public string MsSqlServerConnectionString { get; set; }
        public string CouchDbUri { get; set; }
        public string CouchDbUserName { get; set; }
        public string CouchDbPassword { get; set; }
        public string CouchDBNamePrefix { get; set; }
        public string SyncTables { get; set; }
        public int SyncIntervalInSec { get; set; }

        public List<string> SyncTableList {
            get {
                if(string.IsNullOrWhiteSpace(SyncTables))
                    return new List<string>();

                var list = new List<string>(SyncTables.Trim().Split(",").Select(t => t.Trim()));
                return list;
            }
        }
    }
}
