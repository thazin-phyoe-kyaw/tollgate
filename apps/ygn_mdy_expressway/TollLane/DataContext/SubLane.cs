using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.DataContext {
    [JsonObject("sublane")]
    internal class SubLane : CouchDocument {
    public string _id { get; set; }
    public string _rev { get; set; }
    public string name { get; set; }
    public string id { get; set; }
    public string direction { get; set; }
    public string gateId { get; set; }
    }    
}
