namespace System.Text.Json.Serialization.Converters;

internal sealed class DoubleConverter : JsonConverter<double>
{
	public override void Write(Utf8JsonWriter writer, double value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, double value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, double value, JsonNumberHandling handling)
	{
	}
}
