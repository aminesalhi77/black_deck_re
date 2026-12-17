namespace System.Text.Json.Serialization.Converters;

internal sealed class UInt64Converter : JsonConverter<ulong>
{
	public override void Write(Utf8JsonWriter writer, ulong value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, ulong value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, ulong value, JsonNumberHandling handling)
	{
	}
}
