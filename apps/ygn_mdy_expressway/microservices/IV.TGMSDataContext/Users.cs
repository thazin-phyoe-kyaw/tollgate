using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.TGMSDataContext {
    [JsonObject("users")]
    public class Users : CouchDocument {
        public string _id { get; set; }
        public string name { get; set; }
        public string password { get; set; }
        public Role role { get; set; }
        public bool active { get; set; }
        public string? metadata { get; set; }

        public DateTime createdAt { get; set; }
        public DateTime? updatedAt { get; set; }

        public override string ToString() {
            return name;
        }

    }
}
