using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.ViewModels {
    public class VehicleInfo
    {
        public VehicleInfo() { }
        public string VehicleId { get; set; }
        public string GateId { get; set; }
        public string ImagePath { get; set; }
        public string AnprReading { get; set; }
        public DateTime Time { get; set; }

        public VehicleInfo(byte[] msg) : this(Encoding.Default.GetString(msg))
        {
            
        }

        public VehicleInfo(string msg)
        {
            var msgParts = msg.Split("|");
            VehicleId = msgParts[0];
            GateId = msgParts[1];
            AnprReading = msgParts[2];
            ImagePath = msgParts.Length > 3 ? msgParts[3] : "image";
            DateTime dt;
            var provider = CultureInfo.InvariantCulture;
            var format = "";
            if (DateTime.TryParseExact(msgParts[1], format, provider, DateTimeStyles.None, out dt))
                Time = dt;
            else
                Time = DateTime.Now;
        }
    }
}
