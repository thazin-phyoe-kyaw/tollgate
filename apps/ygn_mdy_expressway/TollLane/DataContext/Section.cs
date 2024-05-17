using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.TollLane.DataContext {
    [JsonObject("sections")]
    internal class Section : CouchDocument {
        public string _id { get; set; }
        public string _rev { get; set; }
        public int count { get; set; }
        public string description { get; set; }
        public string laneId { get; set; }
        public string gateId { get; set; } 
    }
}
