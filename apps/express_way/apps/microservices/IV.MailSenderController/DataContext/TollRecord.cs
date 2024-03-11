using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.MailSenderController.DataContext {
    [JsonObject("toll_records")]
    public class TollRecord : CouchDocument {
        public TollRecord() { }
        public string _id { get; set; }
        public string VehicleId { get; set; }
        public string VehicleClass { get; set; }
        public int TollFare { get; set; }
        public int TotalFare { get; set; }
        public DateTime CreatedAt { get; set; }
        public string FreePassId { get; set; }
        public string FreePass { get; set; }
        public string Metadata { get; set; }
        public string Cashier { get; set; }
        public string TollGateName { get; set; }
        public string TollLaneName { get; set; }
        public string TollGateId { get; set; }
        public string TollLaneId { get; set; }
        public string ImagePath { get; set; }
        public string SlipNumber { get; set; }
    }
}
