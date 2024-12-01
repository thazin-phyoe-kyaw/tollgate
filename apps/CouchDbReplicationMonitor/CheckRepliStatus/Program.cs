

namespace CheckRepliStatus {
    public class Program {
        public static async Task Main(string[] args) {
            var replicationStatusChecker = new CouchDBReplicationStatusChecker("http://localhost:5984");
            await replicationStatusChecker.CheckSchedulerReplicationStatus();
        }
    }
}