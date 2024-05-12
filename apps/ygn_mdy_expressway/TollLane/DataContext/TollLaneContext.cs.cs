using CouchDB.Driver;
using CouchDB.Driver.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using TollLane.DataContext;

namespace TollLane.TollLane.DataContext
{
    internal class TollLaneContext:CouchContext
    {
        [JsonProperty("tolllanes")]
        public CouchDatabase<TollLane> TollLanes { get; set; }
        public CouchDatabase<TollFare> TollFares { get; set; }
        public CouchDatabase<TollGate> TollGates { get; set; }
        public CouchDatabase<TollRecord> TollRecords { get; set; }
        public CouchDatabase<SystemData> SystemData { get; set; }
        public CouchDatabase<Users> Users { get; set; }
        public CouchDatabase<UserLog> UserLogs { get; set; }
        public CouchDatabase<FreePassType> FreePassTypes { get; set; }
        public CouchDatabase<VehicleClass> VehicleClasses { get; set; }
        protected override void OnConfiguring(CouchOptionsBuilder optionsBuilder)
        {
            optionsBuilder
              .UseEndpoint(AppState.Instance.Settings.DBUrl)
            .EnsureDatabaseExists()
              .UseBasicAuthentication(username: AppState.Instance.Settings.DBUserName, password: AppState.Instance.Settings.DBPwd);
        }
    }
}
