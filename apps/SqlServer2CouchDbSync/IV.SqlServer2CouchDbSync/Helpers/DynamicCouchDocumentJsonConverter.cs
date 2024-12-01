using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace IV.SqlServer2CouchDbSync.Helpers {
    public class DynamicCouchDocumentJsonConverter : JsonConverter {
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) {
            if (value is DynamicCouchDocument doc) {
                var jsonObject = new JObject();

                // Add reserved CouchDB fields
                if (!string.IsNullOrEmpty(doc.Id)) {
                    jsonObject["_id"] = doc.Id;
                }
                if (!string.IsNullOrEmpty(doc.Rev)) {
                    jsonObject["_rev"] = doc.Rev;
                }

                // Add dynamic fields to the root object
                foreach (var field in doc.Fields) {
                    jsonObject[field.Key] = field.Value != null ? JToken.FromObject(field.Value, serializer) : JValue.CreateNull();
                }

                jsonObject.WriteTo(writer);
            }
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) {
            var jsonObject = JObject.Load(reader);

            // Extract reserved CouchDB fields
            var id = jsonObject["_id"]?.ToString();
            var rev = jsonObject["_rev"]?.ToString();

            // Remove reserved fields from the JSON object
            jsonObject.Remove("_id");
            jsonObject.Remove("_rev");

            // Map remaining fields to the Fields dictionary
            var fields = jsonObject.ToObject<Dictionary<string, object>>(serializer);

            return new DynamicCouchDocument {
                Id = id,
                Rev = rev,
                Fields = fields
            };
        }

        public override bool CanRead => true;

        public override bool CanWrite => true;

        public override bool CanConvert(Type objectType) {
            return typeof(DynamicCouchDocument).IsAssignableFrom(objectType);
        }
    }
}
