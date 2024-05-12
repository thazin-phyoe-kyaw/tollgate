using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.TollLane.DataContext {
    [JsonObject("vehicle_classes")]
    internal class VehicleClass : CouchDocument {
        public string _id { get; set; }
        public string name { get; set; }
        public int fare { get; set; }
        public string metadata { get; set; }
        public int next_gate1_fare { get; set; }
        public int next_gate2_fare { get; set; }
    }
}
