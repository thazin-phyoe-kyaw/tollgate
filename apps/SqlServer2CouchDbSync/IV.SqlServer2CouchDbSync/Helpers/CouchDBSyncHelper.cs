using CouchDB.Driver.Types;
using CouchDB.Driver;
using IV.SqlServer2CouchDbSync.Helpers;
using Newtonsoft.Json;
using CouchDB.Driver.Extensions;

namespace IV.SqlServer2CouchDbSync {
    public class CouchDBSyncHelper {
        private readonly CouchClient _couchClient;
        private readonly string _databaseNamePrefix;

        public CouchDBSyncHelper(string couchDbUri, string username, string password, string databaseNamePrefix) {
            var customSettings = new JsonSerializerSettings {
                Converters = { new DynamicCouchDocumentJsonConverter() },
                Formatting = Formatting.Indented // Optional for pretty printing
            };

            _couchClient = new CouchClient(new Uri(couchDbUri), c => {
                c.UseBasicAuthentication(username, password);
            }
         );
            _databaseNamePrefix = databaseNamePrefix;
        }

        public async Task SyncDataAsync(List<ChangeRecord> changes, CancellationToken cancellationToken = default(CancellationToken)) {

            foreach (var change in changes) {
                var databaseName =( _databaseNamePrefix + change.TableName).ToLower();
                var database = await _couchClient.GetOrCreateDatabaseAsync<DynamicCouchDocument>(databaseName, null, null, null, null, cancellationToken);

                switch (change.ChangeOperation) {
                    case "D": // Delete operation
                        await DeleteFromCouchDBAsync(database, change.PrimaryKeyColumn, change.RowData, cancellationToken);
                        break;

                    case "I": // Insert operation
                    case "U": // Update operation
                        await InsertOrUpdateCouchDBAsync(database, change.PrimaryKeyColumn, change.RowData, cancellationToken);
                        break;

                    default:
                        Console.WriteLine($"Unknown operation: {change.ChangeOperation}");
                        break;
                }
            }
        }

        private async Task DeleteFromCouchDBAsync(ICouchDatabase<DynamicCouchDocument> database, string primaryKeyCol, Dictionary<string, object> rowData, CancellationToken cancellationToken = default(CancellationToken)) {
            var ctPrimaryKeyCol = "CT_" + primaryKeyCol; // use primary key value from change tracking table because deleted row is not in table
            if (!rowData.ContainsKey(ctPrimaryKeyCol)) {
                Console.WriteLine("Cannot delete. Missing Id field.");
                return;
            }

            string id = rowData[ctPrimaryKeyCol].ToString()!;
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

        private async Task InsertOrUpdateCouchDBAsync(ICouchDatabase<DynamicCouchDocument> database, string primaryKeyCol, Dictionary<string, object> rowData, CancellationToken cancellationToken = default(CancellationToken)) {
            if (!rowData.ContainsKey(primaryKeyCol)) {
                Console.WriteLine("Cannot insert/update. Missing Id field.");
                return;
            }

            string id = rowData[primaryKeyCol].ToString()!;
            try {
                var existingDoc = await database.FindAsync(id, false, cancellationToken);
                var newDoc = CreateDocument(id, rowData);

                if (existingDoc != null) {
                    // Update existing document
                    newDoc.Rev = existingDoc.Rev;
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
