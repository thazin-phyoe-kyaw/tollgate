using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;

namespace IV.SqlServer2CouchDbSync {
    public class ChangeTrackingHelper {
        private readonly string _connectionString;

        public ChangeTrackingHelper(string connectionString) {
            _connectionString = connectionString;
        }

        public async Task<long> GetCurrentChangeTrackingVersionAsync(CancellationToken cancellationToken = default(CancellationToken)) {
            const string query = "SELECT CHANGE_TRACKING_CURRENT_VERSION() AS CurrentVersion";

            try {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(query, connection);

                await connection.OpenAsync();
                var result = await command.ExecuteScalarAsync(cancellationToken);

                return result != null ? Convert.ToInt64(result) : 0;
            }
            catch (Exception ex) {
                Console.WriteLine($"Error retrieving change tracking version: {ex.Message}");
                throw;
            }
        }

        public async Task<Dictionary<string, string>> GetPrimaryKeysAsync(List<string> tableNames, CancellationToken cancellationToken = default(CancellationToken)) {
            var primaryKeys = new Dictionary<string, string>();

            try {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                const string query = @"
           			SELECT tc.TABLE_NAME, c.COLUMN_NAME
                    FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
                    INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE c
                        ON tc.CONSTRAINT_NAME = c.CONSTRAINT_NAME
                    WHERE 
                        tc.TABLE_NAME IN (@TableNames)
                        AND tc.CONSTRAINT_TYPE = 'PRIMARY KEY';";

                // Build a query for multiple tables
                var tableNamesList = string.Join(",", tableNames.Select(t => $"'{t}'"));
                var finalQuery = query.Replace("@TableNames", tableNamesList);

                using var command = new SqlCommand(finalQuery, connection);
                using var reader = await command.ExecuteReaderAsync(cancellationToken);

                while (await reader.ReadAsync()) {
                    var tableName = reader["TABLE_NAME"].ToString();
                    var columnName = reader["COLUMN_NAME"].ToString();

                    if (!string.IsNullOrEmpty(tableName) && !string.IsNullOrEmpty(columnName)) {
                        primaryKeys[tableName!] = columnName!;
                    }
                }
            }
            catch (Exception ex) {
                Console.WriteLine($"Error fetching primary keys: {ex.Message}");
                throw;
            }

            return primaryKeys;
        }

        public async Task<List<ChangeRecord>> GetChangesAsync(Dictionary<string, string> primaryKeys, long lastSyncVersion, CancellationToken cancellationToken = default) {
            var changes = new List<ChangeRecord>();

            try {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync(cancellationToken);

                foreach (var tableEntry in primaryKeys) {
                    var tableName = tableEntry.Key;
                    var primaryKeyColumn = tableEntry.Value;

                    // Query to handle all changes, including deleted rows
                    string changesQuery = $@"
                        SELECT 
                            ct.SYS_CHANGE_VERSION, 
                            ct.SYS_CHANGE_OPERATION, 
                            ct.{primaryKeyColumn} AS CT_{primaryKeyColumn}, 
                            {tableName}.* 
                        FROM CHANGETABLE(CHANGES {tableName}, @lastSyncVersion) AS ct
                        LEFT JOIN {tableName} ON ct.{primaryKeyColumn} = {tableName}.{primaryKeyColumn};";

                    string cleanedSql = Regex.Replace(changesQuery, @"[ ]{2,}", " "); // Replace multiple spaces with one
                    cleanedSql = Regex.Replace(cleanedSql, @"[ \t\r\f\v]+", " "); // Convert other whitespaces to a single space
                    cleanedSql = Regex.Replace(cleanedSql, @"[\r\f\v\t]+", " "); // Ensure special whitespaces reduce to one

                    using var changesCommand = new SqlCommand(cleanedSql, connection);
                    changesCommand.Parameters.AddWithValue("@lastSyncVersion", lastSyncVersion);

                    using var reader = await changesCommand.ExecuteReaderAsync(cancellationToken);
                    while (await reader.ReadAsync(cancellationToken)) {
                        var operation = reader["SYS_CHANGE_OPERATION"].ToString();
                        var changeVersion = Convert.ToInt64(reader["SYS_CHANGE_VERSION"]);

                        // Collect row data, handling potential null values for deleted rows
                        var rowData = new Dictionary<string, object>();
                        for (int i = 0; i < reader.FieldCount; i++) {
                            var columnName = reader.GetName(i);

                            // Exclude system columns from row data
                            if (columnName != "SYS_CHANGE_VERSION" && columnName != "SYS_CHANGE_OPERATION") {
                                rowData[columnName] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                            }
                        }

                        changes.Add(new ChangeRecord {
                            TableName = tableName,
                            ChangeVersion = changeVersion,
                            ChangeOperation = operation,
                            PrimaryKeyColumn = primaryKeyColumn,
                            RowData = rowData
                        });
                    }
                }
            }
            catch (Exception ex) {
                Console.WriteLine($"Error retrieving changes: {ex.Message}");
                // Log the error without re-throwing it to prevent service crashes.
            }

            return changes;
        }
    }
}
