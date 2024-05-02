using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.Utils {
    public static class TypeUtility
    {
        public static T ConvertType<T>(string data) {
            var typeConverter = TypeDescriptor.GetConverter(typeof(T));
            var value = (T)typeConverter.ConvertFromString(data);
            return value;
        }
    }
}
