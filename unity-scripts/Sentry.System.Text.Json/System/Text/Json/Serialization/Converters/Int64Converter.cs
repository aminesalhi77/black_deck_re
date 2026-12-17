namespace System.Text.Json.Serialization.Converters;

internal sealed class Int64Converter : JsonConverter<long>
{
	public override void Write(Utf8JsonWriter writer, long value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, long value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, long value, JsonNumberHandling handling)
	{
	}
}
