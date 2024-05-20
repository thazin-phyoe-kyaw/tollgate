using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CouchDB.Driver.Types;
using Newtonsoft.Json;

namespace TollLane.TollLane.DataContext {
    [JsonObject("barrier_action")]
    internal class BarrierAction: CouchDocument {
        public string _id { get; set; }
        public string _rev { get; set; }
        public int section { get; set; }
        public string laneId { get; set; }  
        public string laneName {  get; set; }   
        public string gateId { get; set; }
        public string gateName { get; set; }
        public DateTime time { get; set; }
        public string type { get; set; }
    }
}
