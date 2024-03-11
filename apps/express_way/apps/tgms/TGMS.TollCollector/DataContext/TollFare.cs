using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.DataContext {
    [JsonObject("toll_fares")]
    internal class TollFare : CouchDocument  {
        public string _id { get; set; }
        public string VehicleClass { get; set; }
        public int Fare { get; set; }
        public string Metadata { get; set; }
        public Boolean Active { get; set; }
    }
}
