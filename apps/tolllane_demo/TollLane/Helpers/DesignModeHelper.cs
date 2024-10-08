using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.Helpers {
    public static class DesignModeHelper {
        public static bool IsInDesignMode(Control control) {
            while (control != null) {
                if (control.Site?.DesignMode == true) {
                    return true;
                }
                control = control.Parent;
            }

            if (Process.GetCurrentProcess().ProcessName == "devenv") {
                return true;
            }

            return LicenseManager.UsageMode == LicenseUsageMode.Designtime;
        }
    }
}
