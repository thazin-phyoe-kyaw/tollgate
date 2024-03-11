using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.DataContext {
    [JsonObject("distination")]
    internal class Distination : CouchDocument {
        public string _id { get; set; }
        public string Name { get; set; }
        public int Sequence { get; set; }
        public string Metadata { get; set; }
        public string Direction { get; set; }
        public Boolean Active { get; set; }
    }
}
