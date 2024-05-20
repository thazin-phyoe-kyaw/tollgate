using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.TollLane.DataContext {
    [JsonObject("gates")]
    internal class TollGate : CouchDocument {
        public string _id { get; set; }
        public string name { get; set; }
        public string slip_header1 { get; set; }
        public string slip_header2 { get; set; }
        public string slip_footer { get; set; }
        public string address { get; set; }
        public string matadata { get; set; }
    }
}
