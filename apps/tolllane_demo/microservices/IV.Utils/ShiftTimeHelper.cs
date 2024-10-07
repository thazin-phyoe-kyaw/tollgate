using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.Utils {
    public static class ShiftTimeHelper
    {
        private static int _shiftGap = 1;
        public static Tuple<DateTime, DateTime> GetShiftTime(DateTime date, int shift)
        {
            var day = new DateTime(date.Year, date.Month, date.Day);
            if (shift == 1)
            {
                var s1Start = day + TimeSpan.FromHours(5);
                var s1End = s1Start + TimeSpan.FromHours(8) - TimeSpan.FromMilliseconds(_shiftGap);
                return new Tuple<DateTime, DateTime>(s1Start, s1End);
            }
            else if (shift == 2)
            {
                var s2Start = day + TimeSpan.FromHours(13);
                var s2End = s2Start + TimeSpan.FromHours(8) - TimeSpan.FromMilliseconds(_shiftGap);
                return new Tuple<DateTime, DateTime>(s2Start, s2End);
            }
            else if (shift == 3)
            {
                var s3Start = day + TimeSpan.FromHours(21);
                var s3End = s3Start + TimeSpan.FromHours(8) - TimeSpan.FromMilliseconds(_shiftGap);
                return new Tuple<DateTime, DateTime>(s3Start, s3End);
            }
            else
            {
                var start = day + TimeSpan.FromHours(5);
                var end = start + TimeSpan.FromHours(24) - TimeSpan.FromMilliseconds(_shiftGap);
                return new Tuple<DateTime, DateTime>(start, end);
            }
        }

        public static DateTime GetSTLShiftDay(this DateTime date)
        {
            var shiftDay = GetShiftTime(date, 0);

            if (date >= shiftDay.Item1 && date <= shiftDay.Item2)
            {
                return date.Date;
            }
            else
            {
                return date.Date - TimeSpan.FromDays(1);
            }
        }

        public static Tuple<DateTime, DateTime> GetSTLShiftMonth(this DateTime date)
        {
            var day = new DateTime(date.Year, date.Month, 1);

            var start = day + TimeSpan.FromHours(5);
            if(start.Month==6 && start.Year == 2019)
            {
                start = new DateTime(2019, 6, 25, 5, 0, 0);
            }
            var firstOfNextMonth = day.AddMonths(1);
            var end = firstOfNextMonth + TimeSpan.FromHours(5) - TimeSpan.FromMilliseconds(1);
            return new Tuple<DateTime, DateTime>(start, end);
        }
    }
}
