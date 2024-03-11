using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.MailSenderController.Helper {
    public static class DateHelper {
            public static string ToStr(this DateTime dt) {
                return dt.ToString(AppState.Instance.TimeFormat);
            }

            public static string ToReportStr(this DateTime dt) {
                return dt.ToString(AppState.Instance.ReportTimeFormat);
            }
    }
}
