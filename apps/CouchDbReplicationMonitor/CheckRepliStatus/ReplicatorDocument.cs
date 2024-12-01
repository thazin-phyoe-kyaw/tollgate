using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckRepliStatus {
    public class ReplicationDocument : CouchDocument {
        [JsonProperty("user_ctx")]
        public UserContext UserContext { get; set; }

        [JsonProperty("source")]
        public ReplicationEndpoint Source { get; set; }

        [JsonProperty("target")]
        public ReplicationEndpoint Target { get; set; }

        [JsonProperty("create_target")]
        public bool CreateTarget { get; set; }

        [JsonProperty("continuous")]
        public bool Continuous { get; set; }

        [JsonProperty("owner")]
        public string Owner { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        public IDictionary<string, object> CustomProperties { get; set; } = new Dictionary<string, object>();
    }

    public class UserContext {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("roles")]
        public List<string> Roles { get; set; }
    }

    public class ReplicationEndpoint {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("headers")]
        public Dictionary<string, string> Headers { get; set; }
    }
}
