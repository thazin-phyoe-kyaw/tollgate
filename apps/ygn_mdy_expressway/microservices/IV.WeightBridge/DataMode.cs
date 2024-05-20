using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.WeightBridge {
    public enum DataMode {
        StartStop,  // Data packets delineated by start and stop bytes
        StartLength // Data packets delineated by start byte and fixed length
    }

}
