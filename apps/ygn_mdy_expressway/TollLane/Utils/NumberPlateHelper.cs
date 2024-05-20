using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.Utils {
    public static class NumberPlateHelper {
        public static string CleanupLPRC100PlateNumber(string numberPlate) {
            var np = numberPlate.Trim('\0').Trim();
            if (np.Length > 3) {
                var regionCode = np.Substring(0, 3);

                //https://en.wikipedia.org/wiki/Vehicle_registration_plates_of_Myanmar
                var regionCodes = new List<string> { "YGN", "MDY", "SHN", "SGG", "AYY", "BGO", "NPW", "TNI", "MON", "RKE", "KCN", "KYH", "KYN", "MGY", "CHN" };
                if (regionCodes.Contains(regionCode)) {
                    np = np.Substring(3);
                }
            }
            np = AddDash(np);
            return np;
        }

        private static string AddDash(string plate) {
            if (plate.Contains("-"))
                return plate;

            const int digitCount = 4;
            var idx = plate.Length - 1;
            var digitFound = 0;
            while (true) {
                if (plate[idx] != ' ') {
                    digitFound++;
                    if (digitFound == digitCount)
                        break;
                }
                idx--;
                if (idx < 0)
                    break;
            }

            var dashedNumber = $"{plate.Substring(0, idx)}-{plate.Substring(idx)}";
            return dashedNumber;
        }
    }
}
