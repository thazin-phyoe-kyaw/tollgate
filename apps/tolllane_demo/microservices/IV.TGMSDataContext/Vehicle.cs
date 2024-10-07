using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.TGMSDataContext {
    [JsonObject("vehicles")]
    public class Vehicle: CouchDocument {
        public string _id { get; set; }
        public string _rev { get; set; }
        public string vehicleId { get; set; }
        public string vehicleClassCode { get; set; }
        public string vehicleclassName { get; set; }
        public string note1 { get; set; }
        public string note2 { get; set; }
        public string description { get; set; }
        public string oldId {  get; set; }
    }
}
