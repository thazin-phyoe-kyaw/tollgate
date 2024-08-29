using CouchDB.Driver;
using CouchDB.Driver.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace IV.TGMSDataContext {
    public class TollLaneContext : CouchContext {

        private static string _dbUrl;
        private static string _userName;
        private static string _password;

        [JsonProperty("tolllanes")]
        public CouchDatabase<TollLane> TollLanes { get; set; }

        [JsonProperty("tollfares")]
        public CouchDatabase<TollFare> TollFares { get; set; }

        [JsonProperty("gates")]
        public CouchDatabase<TollGate> TollGates { get; set; }

        [JsonProperty("tollrecords")]
        public CouchDatabase<TollRecord> TollRecords { get; set; }

        [JsonProperty("systemdata")]
        public CouchDatabase<SystemData> SystemData { get; set; }

        [JsonProperty("users")]
        public CouchDatabase<Users> Users { get; set; }

        [JsonProperty("sections")]
        public CouchDatabase<Section> Sections { get; set; }

        [JsonProperty("userlogs")]
        public CouchDatabase<UserLog> UserLogs { get; set; }

        public CouchDatabase<FreePassType> FreePassTypes { get; set; }

        [JsonProperty("freepasstypes")]
        public CouchDatabase<VehicleClass> VehicleClasses { get; set; }

        [JsonProperty("barrier_action")]
        public CouchDatabase<BarrierAction> BarrierActions { get; set; }

        [JsonProperty("section_detail")]
        public CouchDatabase<SectionDetail> SectionDetail { get; set; }

        [JsonProperty("sublane")]
        public CouchDatabase<SubLane> SubLane { get; set; }

        [JsonProperty("devices")]
        public CouchDatabase<Device> Device { get; set; }

        [JsonProperty("vehicles")]
        public CouchDatabase<Vehicle>Vehicle{ get; set; }

        private TollLaneContext() : base() {
        }


        public static TollLaneContext Create(string dbUrl, string userName, string password) {
            _dbUrl = dbUrl;
            _userName = userName;
            _password = password;

            var context = new TollLaneContext();
            context.Initialize();
            return context;
        }

        private void Initialize() {
            // Any additional initialization can be done here
        }

        protected override void OnConfiguring(CouchOptionsBuilder optionsBuilder) {
            Console.WriteLine(_dbUrl);
            optionsBuilder
              .UseEndpoint(_dbUrl)
            .EnsureDatabaseExists()
              .UseBasicAuthentication(username: _userName, password: _password);
        }
    }
}
