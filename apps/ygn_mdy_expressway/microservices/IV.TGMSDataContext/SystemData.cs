using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.TGMSDataContext {
    [JsonObject("system_data")]
    public class SystemData : CouchDocument {
        public string _id { get; set; }
        public string _rev { get; set; }
        public string name { get; set; }
        public string Id { get; set; }
        public int value { get; set; }
    }
}
