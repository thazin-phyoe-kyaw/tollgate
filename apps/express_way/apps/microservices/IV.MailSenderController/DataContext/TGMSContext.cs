using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using CouchDB.Driver;
using CouchDB.Driver.Options;
using Newtonsoft.Json;

namespace IV.MailSenderController.DataContext {
    public class TGMSContext:CouchContext {

        [JsonProperty("toll_records")]
        public CouchDatabase<TollRecord> TollRecords { get; set; }

        protected override void OnConfiguring(CouchOptionsBuilder optionsBuilder) {
            optionsBuilder
              .UseEndpoint(AppState.Instance.Settings.DBUrl)
              .EnsureDatabaseExists()
              .UseBasicAuthentication(username: AppState.Instance.Settings.DBUserName, password: AppState.Instance.Settings.DBPassword);
        }
    }
}
