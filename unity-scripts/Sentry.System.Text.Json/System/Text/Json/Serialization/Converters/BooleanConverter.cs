namespace System.Text.Json.Serialization.Converters;

internal sealed class BooleanConverter : JsonConverter<bool>
{
	public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, bool value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}
}
