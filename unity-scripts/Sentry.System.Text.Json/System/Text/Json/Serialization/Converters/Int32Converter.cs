namespace System.Text.Json.Serialization.Converters;

internal sealed class Int32Converter : JsonConverter<int>
{
	public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, int value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, int value, JsonNumberHandling handling)
	{
	}
}
