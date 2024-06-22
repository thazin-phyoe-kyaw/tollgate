using IV.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.BarrierController {
    public static class BarrierControllerFactory {
        public static IBarrierController Create(ILogger logger, BarrierConfig config) {
            if(config == null) throw new ArgumentNullException("config");

            if(config.ControllerType == BarrierControllerType.DingTian) {
                return new ExpressWayBarrierControllerWithDingTian(logger, config);
            }
            else {
                return new ExpressWayBarrierControllerWithSerial2(logger, config);
            }
        }
    }
}
