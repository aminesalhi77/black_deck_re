namespace System.Text.Json.Serialization.Converters;

internal sealed class SingleConverter : JsonConverter<float>
{
	public override void Write(Utf8JsonWriter writer, float value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, float value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, float value, JsonNumberHandling handling)
	{
	}
}
