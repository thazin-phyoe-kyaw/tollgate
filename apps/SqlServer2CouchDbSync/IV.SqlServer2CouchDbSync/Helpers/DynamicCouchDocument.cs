using CouchDB.Driver.Types;
using IV.SqlServer2CouchDbSync.Helpers;
using Newtonsoft.Json;

namespace IV.SqlServer2CouchDbSync {
    [JsonConverter(typeof(DynamicCouchDocumentJsonConverter))]
    public class DynamicCouchDocument : CouchDocument {
        [JsonExtensionData]
        public Dictionary<string, object> Fields { get; set; } = new Dictionary<string, object>();

        public DynamicCouchDocument() { }

        public DynamicCouchDocument(string id, Dictionary<string, object> fields) {
            Id = id;
            Fields = fields ?? new Dictionary<string, object>();
        }

        public object this[string field] {
            get => Fields.ContainsKey(field) ? Fields[field] : null;
            set {
                if (field == "_id" || field == "_rev") {
                    throw new ArgumentException($"Field '{field}' is reserved and cannot be set via Fields dictionary.");
                }
                Fields[field] = value;
            }
        }

        public Dictionary<string, object> ToDictionary() {
            var result = new Dictionary<string, object>();

            // Add reserved CouchDB fields
            if (!string.IsNullOrEmpty(Id))
                result["_id"] = Id;
            if (!string.IsNullOrEmpty(Rev))
                result["_rev"] = Rev;

            // Add dynamic fields
            foreach (var field in Fields) {
                result[field.Key] = field.Value;
            }

            return result;
        }
    }
}
