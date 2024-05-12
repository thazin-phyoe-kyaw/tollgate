using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.DataContext {
    [JsonObject("toll_records")]
    internal class TollRecord : CouchDocument {
        public TollRecord() { }
        public string _id { get; set; }
        public string vehicle_id { get; set; }
        public string vehicleclass_code { get; set; }
        public string vehicleclass_name { get; set; }
        public int tollfare { get; set; }
        public int totalfare { get; set; }
        public DateTime created_at { get; set; }
        public string freepass_id { get; set; }
        public string freepass_name { get; set; }
        public string metadata { get; set; }
        public string cashier_id { get; set; }
        public string cashier_name { get; set; }
        public string tollgate_id { get; set; }
        public string tollgate_name { get; set; }
        public string previousgate_code { get; set; }
        public string previousgate_name { get; set; }
        public string nextgate_code { get; set; }
        public string nextgate_name { get; set; }
        public string tolllane_id { get; set; }
        public string tolllane_name { get; set; }
        public string image_path { get; set; }
        public string slipnumber { get; set; }
    }
}
