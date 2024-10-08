using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.ViewModels {
    public class SectionDetailVM {
        public string VehicleClassCode { get; set; }
        public string SublaneName { get; set; }
        public int Count { get; set; }
        public int Amount { get; set; }
        public string TollFareType { get; set; }
    }
}
