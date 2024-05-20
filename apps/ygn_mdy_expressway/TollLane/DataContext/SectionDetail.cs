using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.DataContext {
    [JsonObject("section_detail")]
    internal class SectionDetail : CouchDocument {
        public string _id { get; set; }
        public string _rev { get; set; }
        public int payCar { get; set; }
        public int qrCar { get; set; }
        public int vipCar { get; set; }
        public int freeCar { get; set; }
        public int totalCar { get; set; }
        public int totalAmount { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int section { get; set; }
        public string laneId {get;set;}
        public string gateId { get;set;} 

    }
}
