namespace System.Text.Json.Serialization.Converters;

internal sealed class ByteConverter : JsonConverter<byte>
{
	public override void Write(Utf8JsonWriter writer, byte value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, byte value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, byte value, JsonNumberHandling handling)
	{
	}
}
