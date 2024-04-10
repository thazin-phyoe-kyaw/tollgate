using Dotmim.Sync.MariaDB;
using Dotmim.Sync.MySql;
using Microsoft.Extensions.Options;
using MySqlConnector;
using System.Data;
using System.Data.Common;

namespace IV.WebSyncServer.Helpers {
    public class DBHelper {
        public static string? GetConnectionString(IConfiguration configuration) {
            var activeConnectionStr = configuration.GetSection("Settings").GetValue<string>("ActiveConnStr");
            if(string.IsNullOrEmpty(activeConnectionStr)) {
                return null;
            }

            var connectionString = configuration.GetConnectionString(activeConnectionStr);
            return connectionString;
        }

        public static async Task<string> GetDBConnectionStatus(string connectionString) {
            string connectionState = "??";
            try {
                if (connectionString.StartsWith("MariaDb", StringComparison.OrdinalIgnoreCase)) {
                    using DbConnection connection = new MySqlConnection(connectionString);
                    await connection.OpenAsync();
                    connectionState = connection.State.ToString();
                    await connection.CloseAsync();
                }
                else if (connectionString.StartsWith("MySql", StringComparison.OrdinalIgnoreCase)) {
                    using DbConnection connection = new MySqlConnection(connectionString);
                    await connection.OpenAsync();
                    connectionState = connection.State.ToString();
                    await connection.CloseAsync();
                }
            }
            catch (Exception ex) {
                connectionState = ex.Message;
            }

            return connectionState;
        }
    }
}
