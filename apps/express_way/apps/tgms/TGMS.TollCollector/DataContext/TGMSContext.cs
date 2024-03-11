using CouchDB.Driver;
using CouchDB.Driver.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.DataContext {
    internal class TGMSContext: CouchContext {
        public CouchDatabase<User> Users { get; set; }

        [JsonProperty("toll_lanes")]
        public CouchDatabase<TollLane> TollLanes { get; set; }

        [JsonProperty("toll_gates")]
        public CouchDatabase<TollGate> TollGates { get; set; }

        [JsonProperty("toll_fares")]
        public CouchDatabase<TollFare> TollFares { get; set; }

        [JsonProperty("toll_records")]
        public CouchDatabase<TollRecord> TollRecords { get; set; }

        [JsonProperty("freepass_types")]
        public CouchDatabase<FreePassType> FreePassTypes { get; set; }

        [JsonProperty("system_data")]
        public CouchDatabase<SystemData> SystemData { get; set; }

        [JsonProperty("vehicle_classes")]
        public CouchDatabase<VehicleClass> VehicleClasses { get; set; }

        protected override void OnConfiguring(CouchOptionsBuilder optionsBuilder) {
            optionsBuilder
              .UseEndpoint(AppState.Instance.Settings.DBUrl)
              .EnsureDatabaseExists()
              .UseBasicAuthentication(username: AppState.Instance.Settings.DBUserName, password: AppState.Instance.Settings.DBPwd);
        }
    }
}
