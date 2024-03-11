using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.DataContext {
    [JsonObject("freepass_types")]
    internal class FreePassType : CouchDocument {
        public string _id { get; set; }
        public string Name { get; set; }
        public Types[] Types { get; set; }
    }
    internal class Types {
        public string type { get; set; }
        public string name { get; set; }
    }
}
