namespace System.Text.Json.Serialization.Converters;

internal sealed class SByteConverter : JsonConverter<sbyte>
{
	public override void Write(Utf8JsonWriter writer, sbyte value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, sbyte value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, sbyte value, JsonNumberHandling handling)
	{
	}
}
