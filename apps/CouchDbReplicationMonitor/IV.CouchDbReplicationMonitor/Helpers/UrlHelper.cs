using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.CouchDbReplicationMonitor.Helpers {
    public class UrlHelper {
        public static async Task<bool> IsUrlAliveAsync(string url) {
            try {
                using (HttpClient client = new HttpClient()) {
                    client.Timeout = TimeSpan.FromSeconds(10); // Set a timeout period
                    HttpResponseMessage response = await client.GetAsync(url);
                    return response.IsSuccessStatusCode; // Returns true for status codes 200-299
                }
            }
            catch (HttpRequestException) {
                // Handle request exceptions like 404, 500, etc.
                return false;
            }
            catch (TaskCanceledException) {
                // Handle timeout exceptions
                return false;
            }
            catch (Exception) {
                // Handle other unexpected exceptions
                return false;
            }
        }
    }
}
