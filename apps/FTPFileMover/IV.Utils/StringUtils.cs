using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace IV.Utils {
    public static class StringUtils {
        public static string ToPlural(this string str) {
            return Pluralizer.Instance.Pluralize(str);
        }

        public static string ToSingular(this string str) {
            return Pluralizer.Instance.Singularize(str);
        }

        public static string ToSnakeCase(this string input) {
            if (string.IsNullOrEmpty(input)) { return input; }

            var startUnderscores = Regex.Match(input, @"^_+");
            return startUnderscores + Regex.Replace(input, @"([a-z0-9])([A-Z])", "$1_$2").ToLower();
        }

        public static string ToCamalCase(this string input) {
            if (string.IsNullOrEmpty(input)) { return input; }

            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input).Replace("_", "");
        }
    }
}
