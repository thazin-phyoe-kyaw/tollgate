namespace IV.SqlServer2CouchDbSync {
    public class ChangeRecord {
        public string TableName { get; set; }
        public long ChangeVersion { get; set; }
        public string ChangeOperation { get; set; } // e.g., "I", "U", "D"
        public string PrimaryKeyColumn { get; set; }
        public Dictionary<string, object> RowData { get; set; } // Holds the row's column data
    }
}
