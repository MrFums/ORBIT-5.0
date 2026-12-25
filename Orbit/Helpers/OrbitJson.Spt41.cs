using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Orbit.Helpers;

// The same calls as OrbitJson.Spt5.cs, on the game's Newtonsoft.Json.
internal static class OrbitJson
{
    internal static string Serialize(object value, bool indented = false)
        => JsonConvert.SerializeObject(value, indented ? Formatting.Indented : Formatting.None);

    internal static T Deserialize<T>(string json) => JsonConvert.DeserializeObject<T>(json);

    internal static T Deserialize<T>(string json, JsonSerializerSettings settings) => JsonConvert.DeserializeObject<T>(json, settings);

    internal static JObject ParseObject(string json) => JObject.Parse(json);

    internal static JToken Parse(string json) => JToken.Parse(json);

    internal static string Print(JObject node) => node.ToString(Formatting.Indented);

    internal static bool IsNull(JToken node) => node == null || node.Type == JTokenType.Null;

    internal static string TextOrNull(JToken node) => (string)node;

    internal static string Text(JToken node) => (string)node ?? "";

    internal static T ToObject<T>(JToken node) => node == null ? default : node.ToObject<T>();

    internal static JToken FromObject(object value) => JToken.FromObject(value);
}
