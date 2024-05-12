using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.DataContext {
    [JsonObject("toll_fares")]
    internal class TollFare : CouchDocument {
        public string _id { get; set; }
        public string vehicleclass { get; set; }
        public int next_gate1_fare { get; set; }
        public int next_gate2_fare { get; set; }
        public string metadata { get; set; }
        public Boolean active { get; set; }

    }
}
