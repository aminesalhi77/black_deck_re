namespace System.Text.Json.Serialization.Converters;

internal sealed class UInt32Converter : JsonConverter<uint>
{
	public override void Write(Utf8JsonWriter writer, uint value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, uint value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, uint value, JsonNumberHandling handling)
	{
	}
}
