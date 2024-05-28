using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.ZKAnpr {
    public delegate void RecogizedNumberPlateEventHandler(object sender, RecogizedNumberPlateEventArgs e);
    public class RecogizedNumberPlateEventArgs : EventArgs {
        public List<CarInfo> CarInfoList { get; private set; }

        public RecogizedNumberPlateEventArgs(List<CarInfo> carInfoList) {
            CarInfoList = new List<CarInfo>(carInfoList);
        }
    }

    public delegate void RecogizedNumberPlateEvent2Handler(object sender, RecogizedNumberPlateEvent2Args e);
    public class RecogizedNumberPlateEvent2Args : EventArgs {
        public CarInfo CarInfo { get; private set; }

        public RecogizedNumberPlateEvent2Args(CarInfo carInfo) {
            CarInfo = carInfo;
        }
    }

    public class CarInfo{
        public string NumberPlate { get; set; }
        public string PlateColor { get; set; }
        public float Confidence { get; set; } //1 - 1000
        public Image Image { get; set; }
        public Rectangle Rectangle { get; set; }
        public int ProcessTime { get; set; }
        public string AnprReading { get; set; }
    }

    public class QRInfo {
        public string NumberPlate { get; set; }
        public string Class { get; set; }
        public string FreePass { get; set; } //1 - 1000
        //public Image Image { get; set; }
        public string DistinationId { get; set; }
        public string DistinationName { get; set; }
        public DateTime Time { get; set;}
        public string PreviousGateId { get; set; }
    }
}
