using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.TGMSDataContext {
    [JsonObject("devices")]
    public class Device : CouchDocument {
        public string _id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string ip { get; set; }
        public string type { get; set; }
        public string group { get; set; }
        public string status { get; set; }
        public DateTime lastChecked { get; set; }
        public DateTime statusStartTime { get; set; }
        public int sortOrder { get; set; }
        public string tollGateId { get; set; }
        public string tollGateCode { get; set; }
        public string tollGateName { get; set; }
        public string tollLaneId { get; set; }
        public string tollLaneName { get; set; }
        public DateTime createdAt { get; set; }
        public bool active { get; set; }
    }
}
