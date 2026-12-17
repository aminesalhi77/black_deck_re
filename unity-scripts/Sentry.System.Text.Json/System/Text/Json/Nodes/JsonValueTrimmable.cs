using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Nodes;

internal sealed class JsonValueTrimmable<TValue> : JsonValue<TValue>
{
	private readonly JsonTypeInfo<TValue> _jsonTypeInfo;

	private readonly JsonConverter<TValue> _converter;

	public JsonValueTrimmable(TValue value, JsonConverter<TValue> converter, JsonNodeOptions? options = null)
		: base(default(TValue), (JsonNodeOptions?)null)
	{
	}

	public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null)
	{
	}
}
