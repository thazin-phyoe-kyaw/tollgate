using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.Utils {
    public static class Sound {
        public static void Beep() {
            if (AppState.Instance.TapSound)
                Console.Beep(1800, 40);
        }
    }
}
