using CouchDB.Driver;
using CouchDB.Driver.Extensions;
using CouchDB.Driver.Types;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Text;

namespace CheckRepliStatus {
    public class CouchDBReplicationStatusChecker {
        private readonly ICouchClient _client;

        private readonly string _baseUrl;
        private readonly string _username = "admin";
        private readonly string _password = "Mandalay368";

        public CouchDBReplicationStatusChecker(string databaseUrl) {
            _baseUrl = databaseUrl;
            _client = new CouchClient(databaseUrl, c => {
                c.UseBasicAuthentication(_username, _password);
            });
        }

        public async Task CheckReplicationStatus() {
            var replicatorDb = _client.GetDatabase<ReplicationDocument>("_replicator");

            // Fetch all replication documents
            var replicationDocs = await replicatorDb.ToListAsync();

            foreach (var doc in replicationDocs) {
                string replicationState = doc.CustomProperties.ContainsKey("_replication_state")
                ? doc.CustomProperties["_replication_state"].ToString()
                : "unknown";

                string replicationStateTime = doc.CustomProperties.ContainsKey("_replication_state_time")
                    ? doc.CustomProperties["_replication_state_time"].ToString()
                    : "unknown";

                Console.WriteLine($"Replication ID: {doc.Id}");
                Console.WriteLine($"Replication State: {replicationState}");
                Console.WriteLine($"Replication State Time: {replicationStateTime}");
                Console.WriteLine("-----------------------------");
            }
        }

        public async Task CheckActiveReplications() {
            using (HttpClient client = new HttpClient()) {
                try {
                    var authValue = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_username}:{_password}"));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authValue);


                    var response = await client.GetAsync($"{_baseUrl}/_active_tasks");
                    response.EnsureSuccessStatusCode();
                    var content = await response.Content.ReadAsStringAsync();

                    JArray activeTasks = JArray.Parse(content);

                    foreach (var task in activeTasks) {
                        if (task["type"]?.ToString() == "replication") {
                            Console.WriteLine($"Replication ID: {task["id"]}");
                            Console.WriteLine($"Source: {task["source"]}");
                            Console.WriteLine($"Target: {task["target"]}");
                            Console.WriteLine($"State: Running");
                            Console.WriteLine($"Progress: {task["progress"]}%");
                            Console.WriteLine("-----------------------------");
                        }
                    }
                }
                catch (Exception ex) {
                    Console.WriteLine($"Error fetching replication state: {ex.Message}");
                }
            }
        }

        public async Task CheckReplicationStatus2() {
            using (HttpClient client = new HttpClient()) {
                try {
                    // Set up Basic Authentication
                    var authValue = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_username}:{_password}"));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authValue);

                    // Make the request to get all replication documents
                    var response = await client.GetAsync($"{_baseUrl}/_replicator/_all_docs?include_docs=true");
                    response.EnsureSuccessStatusCode();
                    var content = await response.Content.ReadAsStringAsync();

                    JObject replicationDocs = JObject.Parse(content);

                    foreach (var row in replicationDocs["rows"]) {
                        var doc = row["doc"];
                        if (doc != null) {
                            string id = doc["_id"]?.ToString() ?? "unknown";
                            string state = doc["_replication_state"]?.ToString() ?? "unknown";
                            string stateTime = doc["_replication_state_time"]?.ToString() ?? "unknown";

                            Console.WriteLine($"Replication ID: {id}");
                            Console.WriteLine($"Replication State: {state}");
                            Console.WriteLine($"Replication State Time: {stateTime}");

                            if (state == "error" || state == "retrying") {
                                Console.WriteLine($"Replication encountered an issue and is retrying...");
                                Console.WriteLine($"Error Reason: {doc["reason"]?.ToString() ?? "N/A"}");
                            }
                            else if (state == "triggered") {
                                Console.WriteLine("Replication has been triggered and is running...");
                            }
                            else if (state == "completed") {
                                Console.WriteLine("Replication has successfully completed.");
                            }

                            Console.WriteLine("-----------------------------");
                        }
                    }
                }
                catch (Exception ex) {
                    Console.WriteLine($"Error fetching replication state: {ex.Message}");
                }
            }
        }

        public async Task CheckSchedulerReplicationStatus() {
            using (HttpClient client = new HttpClient()) {
                try {
                    // Set up Basic Authentication
                    var authValue = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_username}:{_password}"));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authValue);

                    // Make the request to the _scheduler/docs?include_docs=true endpoint
                    // _scheduler/docs/_replicator?include_docs=true is also working
                    var response = await client.GetAsync($"{_baseUrl}/_scheduler/docs/_replicator?include_docs=true");
                    response.EnsureSuccessStatusCode();
                    var content = await response.Content.ReadAsStringAsync();

                    JObject schedulerDocs = JObject.Parse(content);

                    foreach (var row in schedulerDocs["docs"]) {
                        string database = row["database"]?.ToString() ?? "unknown";
                        if (database == "_replicator") {
                            string docId = row["doc_id"]?.ToString() ?? "unknown";
                            string replicationId = row["id"]?.ToString() ?? "unknown";
                            string state = row["state"]?.ToString() ?? "unknown";
                            string source = row["source"]?.ToString() ?? "unknown";
                            string target = row["target"]?.ToString() ?? "unknown";
                            string errorInfo = row["info"]?["error"]?.ToString() ?? "N/A";
                            int errorCount = row["error_count"]?.ToObject<int>() ?? 0;
                            string lastUpdated = row["last_updated"]?.ToString() ?? "unknown";

                            var lastUpdatedDate = row["last_updated"]?.ToObject<DateTime?>();
                            if (lastUpdatedDate != null) {
                                lastUpdatedDate = lastUpdatedDate?.ToLocalTime();
                            }



                            Console.WriteLine($"Replication Document ID: {docId}");
                            Console.WriteLine($"Replication Task ID: {replicationId}");
                            Console.WriteLine($"Source: {source}");
                            Console.WriteLine($"Target: {target}");
                            Console.WriteLine($"State: {state}"); //crashing, error, running, completed
                            Console.WriteLine($"Error Count: {errorCount}");
                            Console.WriteLine($"Last Updated: {lastUpdated}");
                            Console.WriteLine($"Last Updated: {lastUpdatedDate}");

                            if (!string.IsNullOrEmpty(errorInfo)) {
                                Console.WriteLine($"Error Info: {errorInfo}");
                            }

                            Console.WriteLine("-----------------------------");
                        }
                    }
                }
                catch (Exception ex) {
                    Console.WriteLine($"Error fetching replication state: {ex.Message}");
                }
            }
        }
    }

}
