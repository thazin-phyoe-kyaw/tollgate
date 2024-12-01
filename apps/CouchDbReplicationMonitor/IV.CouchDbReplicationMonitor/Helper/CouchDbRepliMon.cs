using CouchDB.Driver.Options;
using CouchDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using CouchDB.Driver.Types;
using CouchDB.Driver.Extensions;

namespace CouchDbReplicationMonitor.Helper {
    public class CouchDbRepliMon {
        private readonly ICouchClient _client;
        public CouchDbRepliMon(string databaseUrl, string username, string password) {
            _client = new CouchClient(databaseUrl, c => {
                c.UseBasicAuthentication(username, password);
            });
        }

        public async Task MonitorReplications() {
            var replicatorDb = _client.GetDatabase<CouchDocument>("_replicator");

            // Fetch all replication documents
            var replicationDocs = await replicatorDb.ToListAsync();

            foreach (var doc in replicationDocs) {
                if (doc["error"] != null) {
                    string source = doc["source"].ToString();
                    string target = doc["target"].ToString();
                    if (await IsPingSuccessful(target)) {
                        Console.WriteLine($"Ping to {target} successful, restarting replication.");

                        // Remove old replication document
                        await _client.RemoveReplicationAsync(source, target, new CouchReplication { Continuous = true });
                        await _client.ReplicateAsync(source, target, new CouchReplication { Continuous = true });

                        Console.WriteLine($"Replication to {target} restarted successfully.");
                    }
                    else {
                        Console.WriteLine($"Ping to {target} failed, skipping.");
                    }
                }
            }
        }

        private async Task<bool> IsPingSuccessful(string targetUrl) {
            try {
                using (HttpClient client = new HttpClient()) {
                    var response = await client.GetAsync(targetUrl);
                    return response.IsSuccessStatusCode;
                }
            }
            catch {
                return false;
            }
        }
    }
}
