using CouchDB.Driver.Types;
using CouchDB.Driver;

namespace IV.SqlServer2CouchDbSync {
    public class CouchDBSyncHelper {
        private readonly CouchClient _couchClient;
        private readonly string _databaseNamePrefix;

        public CouchDBSyncHelper(string couchDbUri, string username, string password, string databaseNamePrefix) {
            _couchClient = new CouchClient(new Uri(couchDbUri), c => { 
            c.UseBasicAuthentication(username, password)); 
        }
            _databaseNamePrefix = databaseNamePrefix;
        }

        public async Task SyncDataAsync(List<ChangeRecord> changes, CancellationToken cancellationToken = default(CancellationToken)) {

            foreach (var change in changes) {
                var databaseName =( _databaseNamePrefix + change.TableName).ToLower();
                var database = await _couchClient.GetOrCreateDatabaseAsync<CouchDocument>(databaseName, null, null, null, null, cancellationToken);

                switch (change.ChangeOperation) {
                    case "D": // Delete operation
                        await DeleteFromCouchDBAsync(database, change.RowData, cancellationToken);
                        break;

                    case "I": // Insert operation
                    case "U": // Update operation
                        await InsertOrUpdateCouchDBAsync(database, change.RowData, cancellationToken);
                        break;

                    default:
                        Console.WriteLine($"Unknown operation: {change.ChangeOperation}");
                        break;
                }
            }
        }

        private async Task DeleteFromCouchDBAsync(ICouchDatabase<CouchDocument> database, Dictionary<string, object> rowData, CancellationToken cancellationToken = default(CancellationToken)) {
            if (!rowData.ContainsKey("Id")) {
                Console.WriteLine("Cannot delete. Missing Id field.");
                return;
            }

            string id = rowData["Id"].ToString()!;
            try {
                var existingDoc = await database.FindAsync(id, false, cancellationToken);
                if (existingDoc != null) {
                    await database.RemoveAsync(existingDoc, false, cancellationToken);
                    Console.WriteLine($"Deleted document with Id: {id}");
                }
            }
            catch (Exception ex) {
                Console.WriteLine($"Failed to delete document with Id: {id}. Error: {ex.Message}");
            }
        }

        private async Task InsertOrUpdateCouchDBAsync(ICouchDatabase<CouchDocument> database, Dictionary<string, object> rowData, CancellationToken cancellationToken = default(CancellationToken)) {
            if (!rowData.ContainsKey("Id")) {
                Console.WriteLine("Cannot insert/update. Missing Id field.");
                return;
            }

            string id = rowData["Id"].ToString()!;
            try {
                var existingDoc = await database.FindAsync(id, false, cancellationToken);
                var newDoc = CreateDocument(id, rowData);

                if (existingDoc != null) {
                    // Update existing document
                    await database.AddOrUpdateAsync(newDoc, false, cancellationToken);
                    Console.WriteLine($"Updated document with Id: {id}");
                }
                else {
                    // Insert new document                    
                    await database.AddAsync(newDoc, false, cancellationToken);
                    Console.WriteLine($"Inserted document with Id: {id}");
                }
            }
            catch (Exception ex) {
                Console.WriteLine($"Failed to insert/update document with Id: {id}. Error: {ex.Message}");
            }
        }

        public static DynamicCouchDocument CreateDocument(string docId, Dictionary<string, object> rowData) {
            // Create a dynamic CouchDB document
            var doc = new DynamicCouchDocument {
                Id = docId  // Set the document ID (assumed primary key)
            };

            foreach (var key in rowData.Keys) {
                if (rowData[key] != DBNull.Value) {
                    doc[key] = rowData[key];
                }
            }

            return doc;
        }
    }
}
