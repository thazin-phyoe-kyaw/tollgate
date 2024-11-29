using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IV.SqlServer2CouchDbSync.Helpers {
    public class DocumentConverter : JsonConverter<DynamicCouchDocument> {
        public override DynamicCouchDocument? ReadJson(JsonReader reader, Type objectType, DynamicCouchDocument? existingValue, bool hasExistingValue, JsonSerializer serializer) {
            throw new NotImplementedException();
        }

        public override void WriteJson(JsonWriter writer, DynamicCouchDocument value, JsonSerializer serializer) {
            writer.WriteStartObject();

            // Write the _id and _rev properties
            if (!string.IsNullOrEmpty(value.Id)) {
                writer.WritePropertyName("_id");
                writer.WriteValue(value.Id);
            }

            if (!string.IsNullOrEmpty(value.Rev)) {
                writer.WritePropertyName("_rev");
                writer.WriteValue(value.Rev);
            }

            // Write the properties from Fields at the root level
            if (value.Fields != null) {
                var fieldsProperties = value.Fields.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

                foreach (var prop in fieldsProperties) {
                    var propName = prop.Name;
                    var propValue = prop.GetValue(value.Fields);

                    writer.WritePropertyName(propName);
                    serializer.Serialize(writer, propValue);
                }
            }

            writer.WriteEndObject();
        }

        //public override DynamicCouchDocument ReadJson(JsonReader reader, Type objectType, Document existingValue, bool hasExistingValue, JsonSerializer serializer) {
        //    JObject jo = JObject.Load(reader);

        //    var doc = new DynamicCouchDocument();

        //    doc.Id = jo["_id"]?.ToString();
        //    doc.Rev = jo["_rev"]?.ToString();

        //    var fields = new Fields();
        //    var fieldsProperties = typeof(Fields).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        //    foreach (var prop in fieldsProperties) {
        //        if (jo.TryGetValue(prop.Name, StringComparison.OrdinalIgnoreCase, out JToken token)) {
        //            var value = token.ToObject(prop.PropertyType, serializer);
        //            prop.SetValue(fields, value);
        //        }
        //    }

        //    doc.Fields = fields;

        //    return doc;
        //}
    }
}
