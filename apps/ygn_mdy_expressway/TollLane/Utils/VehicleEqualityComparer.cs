using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TGMS.TollCollector.ViewModels;

namespace TGMS.TollCollector.Utils {
    internal class VehicleEqualityComparer : IEqualityComparer<VehicleInfo> {
        public bool Equals(VehicleInfo? x, VehicleInfo? y) {
            if(x == null && y == null) return true; 
            if(x == y) return true;
            if (ReferenceEquals(x, y)) return true; 

            if(x.VehicleId == y.VehicleId)
                return true;

            return false;
        }

        public int GetHashCode([DisallowNull] VehicleInfo obj) {
            return obj.VehicleId.GetHashCode();
        }
    }
}
