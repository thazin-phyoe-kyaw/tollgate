using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.TollLane.DataContext {
    [JsonObject("freepass_types")]
    public class FreePassType : CouchDocument {
        public string _id { get; set; }
        public string name { get; set; }
        public Types[] type { get; set; }
    }
    public class Types {
        public string type { get; set; }
        public string name { get; set; }
    }
}
