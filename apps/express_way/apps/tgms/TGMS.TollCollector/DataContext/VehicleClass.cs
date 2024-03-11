using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.DataContext {
    [JsonObject("vehicle_classes")]
    internal class VehicleClass : CouchDocument {
        public string _id { get; set; }
        public string Name { get; set; }
        public int fare { get; set; }
        public string Metadata { get; set; }
    }
}
