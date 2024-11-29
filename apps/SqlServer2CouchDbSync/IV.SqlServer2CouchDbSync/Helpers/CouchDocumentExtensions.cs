using CouchDB.Driver.Types;

namespace IV.SqlServer2CouchDbSync {
    public static class CouchDocumentExtensions {
        public static DynamicCouchDocument ToDynamicCouchDocument(this CouchDocument couchDoc) {
            var dynamicDoc = new DynamicCouchDocument {
                Id = couchDoc.Id,
                Rev = couchDoc.Rev
            };

            foreach (var property in couchDoc.GetType().GetProperties()) {
                if (property.Name != "Id" && property.Name != "Rev" && property.CanRead) {
                    var value = property.GetValue(couchDoc);
                    dynamicDoc.Fields[property.Name] = value;
                }
            }

            return dynamicDoc;
        }
    }
}
