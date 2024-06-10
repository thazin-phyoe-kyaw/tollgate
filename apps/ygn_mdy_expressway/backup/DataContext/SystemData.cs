using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.TollLane.DataContext {
        [JsonObject("system_data")]
        internal class SystemData : CouchDocument {
            public string _id { get; set; }
            public string _rev { get; set; }
            public string name { get; set; }
            public string Id { get; set; }
            public int value { get; set; }
        }
}
