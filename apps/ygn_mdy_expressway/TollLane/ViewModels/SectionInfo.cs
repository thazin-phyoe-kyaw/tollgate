using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.TollLane.ViewModels {
    internal class SectionInfo {
        public int section { get; set; }
        public int payCar { get; set; }
        public int freeCar { get; set; }
        public int vipCar { get; set; }
        public int qrCar { get; set; }
        public int voucherCar { get; set; }
        public int manualCar { get; set; }
        public int sectionTotalCount {  get; set; }
        public int SectionTotalAmount { get; set; }
        public DateTime SectionStartTime { get; set; }
    }
}
