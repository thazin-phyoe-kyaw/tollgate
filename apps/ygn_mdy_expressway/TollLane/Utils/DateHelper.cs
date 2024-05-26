using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.TollLane.Utils {
    public static class DateHelper {
        public static string ToStr(this DateTime dt) {
            return dt.ToString(AppState.Instance.TimeFormat);
        }
        public static string ToSlipStr(this DateTime dt) {
            return dt.ToString(AppState.Instance.TimeSlipFormat);
        }
        public static string ToDateOnlyStr(this DateTime dt) {
            return dt.ToString(AppState.Instance.Dateformat);
        }
        public static string ToTimeOnlyStr(this DateTime dt) {
            return dt.ToString(AppState.Instance.TimeOnlyFormat);
        }

    }
}
