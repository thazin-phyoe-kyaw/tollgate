using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.DataContext {
    [JsonObject("toll_gates")]
    internal class TollGate : CouchDocument {
        public string _id { get; set; }
        public string Name { get; set; }
        public string SlipHeader1 { get; set; }
        public string SlipHeader2 { get; set; }
        public string SlipFooter { get; set; }
        public string Address { get; set; }
        public string Metadata { get; set; }
        public string Description { get; set; }
        public int UpSequence { get; set; }
        public int DownSequence { get; set; } 
    }
}
