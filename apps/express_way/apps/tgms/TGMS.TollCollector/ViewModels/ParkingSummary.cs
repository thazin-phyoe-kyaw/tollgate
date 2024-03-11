using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.ViewModels {
    public class ParkingSummary {
        public int CarCount { get; set; }
        public decimal CollectedAmount { get; set; }
        public int FreeCarCount { get; set; }
        public int RedemptionCarCount { get; set; }
    }
}
