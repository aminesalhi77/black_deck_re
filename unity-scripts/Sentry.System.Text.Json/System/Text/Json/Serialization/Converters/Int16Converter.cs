namespace System.Text.Json.Serialization.Converters;

internal sealed class Int16Converter : JsonConverter<short>
{
	public override void Write(Utf8JsonWriter writer, short value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, short value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, short value, JsonNumberHandling handling)
	{
	}
}
