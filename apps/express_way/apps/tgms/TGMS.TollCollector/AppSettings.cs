using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TGMS.TollCollector.LprCameras;

namespace TGMS.TollCollector {
    internal class AppSettings {       
        public string TollLaneId { get; set; }
        public string DBUrl { get; set; }
        public string DBUserName { get; set; }
        public string DBPwd { get; set; }
        public string APPType { get; set;}
    }
}
