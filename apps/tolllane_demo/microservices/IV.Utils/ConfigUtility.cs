using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace IV.Utils {
    public class ConfigUtility
    {
        static ConfigUtility() {
            var builder = new ConfigurationBuilder()
                //.SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appSettings.json");   

            Configuration = builder.Build();  
        }
        private static IConfiguration Configuration { get; }

        public static T GetAppConfig<T>(string key) {
            var result = default(T);
            try {

                var tmp = Configuration.GetSection(key).Value;
                result = TypeUtility.ConvertType<T>(tmp);
            }
            catch (Exception ex) {
                // ignored
            }

            return result;
        }

        public static string GetConnectionString(string name = "DefaultConnection") {
            var result = string.Empty;
            try {

                var connStr = Configuration.GetConnectionString(name);
                result = connStr;
            }
            catch (Exception ex) {
                // ignored
            }

            return result;
        }
    }
}
