using CouchDB.Driver;
using CouchDB.Driver.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.TollLane.DataContext
{
    internal class TollLaneContext:CouchContext
    {
        [JsonProperty("tolllanes")]
        public CouchDatabase<TollLane> TollLanes { get; set; }
        protected override void OnConfiguring(CouchOptionsBuilder optionsBuilder)
        {
            optionsBuilder
              .UseEndpoint(AppState.Instance.Settings.DBUrl)
            .EnsureDatabaseExists()
              .UseBasicAuthentication(username: AppState.Instance.Settings.DBUserName, password: AppState.Instance.Settings.DBPwd);
        }
    }
}
