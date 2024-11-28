using Microsoft.Data.SqlClient;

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


        public async Task<List<ChangeRecord>> GetChangesAsync(Dictionary<string, string> primaryKeys, long lastSyncVersion, CancellationToken cancellationToken = default(CancellationToken)) {
            var changes = new List<ChangeRecord>();

            try {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                foreach (var tableEntry in primaryKeys) {
                    var tableName = tableEntry.Key;
                    var primaryKeyColumn = tableEntry.Value;

                    string changesQuery = $@"
                SELECT 
                    ct.SYS_CHANGE_VERSION, 
                    ct.SYS_CHANGE_OPERATION, 
                    {tableName}.* 
                FROM CHANGETABLE(CHANGES {tableName}, @lastSyncVersion) AS ct
                JOIN {tableName} ON ct.{primaryKeyColumn} = {tableName}.{primaryKeyColumn};";

                    using var changesCommand = new SqlCommand(changesQuery, connection);
                    changesCommand.Parameters.AddWithValue("@lastSyncVersion", lastSyncVersion);

                    using var reader = await changesCommand.ExecuteReaderAsync(cancellationToken);
                    while (await reader.ReadAsync()) {
                        var operation = reader["SYS_CHANGE_OPERATION"].ToString();
                        var changeVersion = Convert.ToInt64(reader["SYS_CHANGE_VERSION"]);

                        var rowData = new Dictionary<string, object>();
                        for (int i = 0; i < reader.FieldCount; i++) {
                            var columnName = reader.GetName(i);
                            if (columnName != "SYS_CHANGE_VERSION" && columnName != "SYS_CHANGE_OPERATION") {
                                rowData[columnName] = reader.GetValue(i);
                            }
                        }

                        changes.Add(new ChangeRecord {
                            TableName = tableName,
                            ChangeVersion = changeVersion,
                            ChangeOperation = operation,
                            RowData = rowData
                        });
                    }
                }
            }
            catch (Exception ex) {
                Console.WriteLine($"Error retrieving changes: {ex.Message}");
                //throw;
            }

            return changes;
        }

    }
}
