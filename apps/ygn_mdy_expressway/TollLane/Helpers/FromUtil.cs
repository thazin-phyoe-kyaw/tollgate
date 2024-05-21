using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.Helpers {
    public static class FromUtil {
        public static void InvokeIfRequired(this Control c, Action<Control> action) {
            if (c.InvokeRequired) {
                c.Invoke(new Action(() => action(c)));
            }
            else {
                action(c);
            }
        }
    }
}
