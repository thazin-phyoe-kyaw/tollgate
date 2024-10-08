using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane {
    internal class AppSettings {
        public string TollLaneId { get; set; }
        public string DBUrl { get; set; }
        public string DBUserName { get; set; }
        public string DBPwd { get; set; }
        public string APPType { get; set; }
        public string GateId { get; set; }
        public string GateCode { get; set; }
        public string Resolution { get; set; }
        public int DisplayIdelSec { get; set; }
        public string TFIType { get; set; } 
    }
}
