using CouchDB.Driver.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.DataContext {
    internal class User : CouchDocument {
        public string _id { get; set; }
        public string name{ get; set; }
        public string password { get; set; }
        public Role role { get; set; }
        public bool active { get; set; }
        public string? metadata { get; set; }

        public DateTime created_at { get; set; }
        public DateTime? updated_at { get; set; }

        public override string ToString() {
            return name;
        }
    }
}
