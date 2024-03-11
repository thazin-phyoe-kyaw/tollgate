using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.ViewModels {
    public class TimeComboItem
    {
        public TimeComboItem(int minute) {
            Minute = TimeSpan.FromMinutes(minute);
        }
        public TimeSpan Minute { get;}

        public override string ToString() {
            var currentTime = DateTime.Today + Minute;
            return currentTime.ToString("hh:mm tt");
        }
    }
}
