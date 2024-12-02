using CouchDB.Driver;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.CouchDbReplicationMonitor.Helpers {
    internal class CouchDbReplicationHelper {
        private readonly string _databaseUrl;
        private readonly CouchClient _couchClient;

        public CouchDbReplicationHelper(string couchDbUri, string username, string password) {
            _databaseUrl = couchDbUri;

            _couchClient = new CouchClient(new Uri(couchDbUri), c => {
                c.UseBasicAuthentication(username, password);
            });
        }

        public void GetReplicationRecords() {
            // Implementation here
        }

        public async Task<bool> IsCouchDbReachableAndActive() {
            var exists = await _couchClient.ExistsAsync(_databaseUrl);
            return exists;
        }

        public void MonitorReplication() {
            //get replication records using GetReplicationRecords
            //filter not active records
            //group not active records by db-url
            //check remote_db_url is dead or alive using IsUrlAliveAsync(remote_db_url)
            //if dead, do nothing
            //if alive, check db is active or not using IsCouchDbReachableAndActive(remote_db_url)
            //if not active, do nothing
            //if db is active, remove replication reacord and create new one
        }
    }
}
