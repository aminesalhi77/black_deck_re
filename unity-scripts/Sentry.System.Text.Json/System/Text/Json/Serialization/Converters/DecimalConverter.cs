namespace System.Text.Json.Serialization.Converters;

internal sealed class DecimalConverter : JsonConverter<decimal>
{
	public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, decimal value, JsonNumberHandling handling)
	{
	}
}
