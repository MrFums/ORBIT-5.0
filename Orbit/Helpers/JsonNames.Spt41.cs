// 5.0's System.Text.Json names, on 4.1's Newtonsoft.Json.
global using JsonNode = Newtonsoft.Json.Linq.JToken;
global using JsonObject = Newtonsoft.Json.Linq.JObject;
global using JsonArray = Newtonsoft.Json.Linq.JArray;
global using JsonPropertyNameAttribute = Newtonsoft.Json.JsonPropertyAttribute;

namespace Orbit;

// System.Text.Json needs [JsonInclude] on a public field; Newtonsoft writes them anyway.
[System.AttributeUsage(System.AttributeTargets.Field | System.AttributeTargets.Property)]
internal sealed class JsonIncludeAttribute : System.Attribute { }
