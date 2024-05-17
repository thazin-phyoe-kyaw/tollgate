using CouchDB.Driver.Types;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TollLane.TollLane.DataContext;

namespace TollLane.TollLane.DataContext {
    internal class UserLog: CouchDocument {

        public string _id { get; set; }
        public string user_id { get; set; }
        public string lane_id { get; set; }
        public string gate_id { get; set; }
        public DateTime time { get; set; }

        public UserActivity activity { get; set; }

        public string note { get; set; }
        public string note2 { get; set; }
    }
}
