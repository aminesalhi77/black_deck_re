namespace System.Text.Json.Nodes;

internal sealed class JsonValueTrimmable : JsonValue<TValue>
{
	private readonly JsonTypeInfo<TValue> _jsonTypeInfo; //Field offset: 0x0
	private readonly JsonConverter<TValue> _converter; //Field offset: 0x0

	public JsonValueTrimmable`1(TValue value, JsonConverter<TValue> converter, Nullable<JsonNodeOptions> options = null) { }

	public virtual void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}

