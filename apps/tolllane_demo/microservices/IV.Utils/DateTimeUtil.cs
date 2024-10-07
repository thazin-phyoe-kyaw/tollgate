using System;

namespace IV.Utils {
    public static class DateTimeUtil {
        public static string ToMyanmarDate(this DateTime dt) {
            var months = new[]{
                "ဇန်နဝါရီ",
                "ဖေဖော်ဝါရီ",
                "မတ်",
                "ဧပြီ",
                "မေ",
                "ဇွန်",
                "ဇူလိုင်",
                "ဩဂုတ်",
                "စက်တင်ဘာ",
                "အောက်တိုဘာ",
                "နိုဝင်ဘာ",
                "ဒီဇင်ဘာ"
            };

            var year = dt.Year.ToMyanmarNumber();
            var month = months[dt.Month - 1];
            var day = dt.Day.ToMyanmarNumber();
            var str = $"{year}ခုနှစ်၊ {month}လ၊ {day}ရက်";
            return str;
        }

        public static string ToMyanmarMonth(this DateTime dt)
        {
            var months = new[]{
                "ဇန်နဝါရီ",
                "ဖေဖော်ဝါရီ",
                "မတ်",
                "ဧပြီ",
                "မေ",
                "ဇွန်",
                "ဇူလိုင်",
                "ဩဂုတ်",
                "စက်တင်ဘာ",
                "အောက်တိုဘာ",
                "နိုဝင်ဘာ",
                "ဒီဇင်ဘာ"
            };

            var year = dt.Year.ToMyanmarNumber();
            var month = months[dt.Month - 1];
            var str = $"{year}ခုနှစ်၊ {month}လ";
            return str;
        }

        public static string ToMyanmarShortDate(this DateTime dt) {
            var year = dt.Year.ToMyanmarNumber();
            var month = dt.Month.ToMyanmarNumber();
            var day = dt.Day.ToMyanmarNumber();
            var str = $"{day}-{month}-{year}";
            return str;
        }

        public static string ToMyanmarTime(this DateTime dt, bool secondRequired = false) {
            var hour = dt.Hour.ToMyanmarNumber();
            hour = LeadingZero(hour);

            var minute = dt.Minute.ToMyanmarNumber();
            minute = LeadingZero(minute);

            var str = $"{hour}:{minute}";
            if (secondRequired) {
                var second = dt.Second.ToMyanmarNumber();
                second = LeadingZero(second);

                str += ":" + second;
            }
            return str;
        }

        public static string ToMyanmarShortDateTime(this DateTime dt, bool secondRequired = false) {
            return $"{dt.ToMyanmarShortDate()} {dt.ToMyanmarTime(secondRequired)}";
        }

        private static string LeadingZero(string mmStr) {
            if (mmStr.Length == 0)
                mmStr = "၀၀";
            else if (mmStr.Length == 1)
                mmStr = "၀" + mmStr;
            return mmStr;
        }

        public static string ToReadableString(TimeSpan span)
        {
            var formatted =
                $"{(span.Duration().Days > 0 ? $"{span.Days:0} day{(span.Days == 1 ? string.Empty : "s")}, " : string.Empty)}" +
                $"{(span.Duration().Hours > 0 ? $"{span.Hours:0} hour{(span.Hours == 1 ? string.Empty : "s")}, " : string.Empty)}" +
                $"{(span.Duration().Minutes > 0 ? $"{span.Minutes:0} minute{(span.Minutes == 1 ? string.Empty : "s")}, " : string.Empty)}";
            //span.Duration().Seconds > 0 ? string.Format("{0:0} second{1}", span.Seconds, span.Seconds == 1 ? String.Empty : "s") : string.Empty);

            if (formatted.EndsWith(", ")) formatted = formatted.Substring(0, formatted.Length - 2);

            if (string.IsNullOrEmpty(formatted)) formatted = "0 seconds";

            return formatted;
        }

        public static string ToMyanmarString(this TimeSpan span) {
            var datStr = span.Duration().Days > 0 ? $"{span.Days.ToMyanmarNumber():0} ရက်, " : string.Empty;
            var houtStr = span.Duration().Hours > 0 ? $"{span.Hours.ToMyanmarNumber():0} နာရီ, " : string.Empty;

            var formatted = $"{datStr}{houtStr}";

            if (formatted.EndsWith(", ")) formatted = formatted.Substring(0, formatted.Length - 2);

            if (string.IsNullOrEmpty(formatted)) formatted = "၀ စက္ကန့်";

            return formatted;
        }
    }
}
