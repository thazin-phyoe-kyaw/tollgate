using IV.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.BarrierController {
    public static class BarrierControllerFactory {
        public static IBarrierController Create(BarrierConfig config) {
            if(config == null) throw new ArgumentNullException("config");

            if(config.ControllerType == BarrierControllerType.DingTian) {
                return new ExpressWayBarrierControllerWithDingTian(config);
            }
            else if (config.ControllerType == BarrierControllerType.USB) {
                return new ExpressWayBarrierControllerWithUSB(config);
            }
            else {
                return new ExpressWayBarrierControllerWithSerial(config);
            }
        }
    }
}
