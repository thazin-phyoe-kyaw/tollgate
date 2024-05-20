using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.TollLane.DataContext {
    [JsonObject("vehicleclasses")]
    internal class VehicleClass : CouchDocument {
        public string _id { get; set; }
        public string Id { get; set; }
        public string ClassCode { get; set; }
        public string Name { get; set; }
        public int Weight { get; set; }
        public int AllowWeight { get; set; }
        public bool HasLoadedUnloadedStatus {  get; set; }
    }
}
