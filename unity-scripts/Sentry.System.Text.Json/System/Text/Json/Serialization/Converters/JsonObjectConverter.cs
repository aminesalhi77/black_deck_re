using System.Text.Json.Nodes;

namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonObjectConverter : JsonConverter<JsonObject>
{
	public override void Write(Utf8JsonWriter writer, JsonObject value, JsonSerializerOptions options)
	{
	}
}
