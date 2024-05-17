using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.TollLane.DataContext {
    [JsonObject("tollfares")]
    internal class TollFare : CouchDocument {
        public string _id { get; set; }
        public string VehicleClass { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string FromCode { get; set; }
        public string ToCode { get; set; }
        public string Metadata { get; set; }
        public int Fare { get; set; }
        public Boolean Active { get; set; }
        public string GateCode { get; set; }

    }
}
