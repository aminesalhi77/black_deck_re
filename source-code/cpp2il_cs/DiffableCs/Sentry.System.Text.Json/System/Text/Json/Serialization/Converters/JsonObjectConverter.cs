namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonObjectConverter : JsonConverter<JsonObject>
{

	public JsonObjectConverter() { }

	public virtual void Write(Utf8JsonWriter writer, JsonObject value, JsonSerializerOptions options) { }

}

