using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.TollLane.DataContext {
    [JsonObject("tollrecords")]
    internal class TollRecord : CouchDocument {
        public TollRecord() { }
        public string _id { get; set; }
        public string vehicleId { get; set; }
        public string vehicleClassCode { get; set; }
        public string vehicleclassName { get; set; }
        public int tollFare { get; set; }
        public int totalFare { get; set; }
        public DateTime createdAt { get; set; }
        public string freePassId { get; set; }
        public string freePass { get; set; }
        public string metadata { get; set; }
        public string cashier { get; set; }
        public string tollGateId{ get; set; }
        public string tollGateName { get; set; }
        public string fromGateCode { get; set; }
        public string fromGateName { get; set; }
        public string toGateCode { get; set; }
        public string toGateName { get; set; }
        public string tollLaneId { get; set; }
        public string tollLaneName { get; set; }
        public string imagePath { get; set; }
        public string slipNumber { get; set; }
        public int weight { get; set; }
        public int allowedWeight { get; set; }
        public bool IsLoadedVehicle { get; set; }
        public int section { get; set; }
        public bool isFreePass { get; set; }
        public bool isQR { get; set; }
        public string directionName {  get; set; }
        public string direction { get; set; }
        public string sublaneName { get; set; }
        public string sublaneId { get; set; } 
      
    }
}
