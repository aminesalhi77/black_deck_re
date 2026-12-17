namespace System.Text.Json.Serialization.Converters;

internal sealed class StringConverter : JsonConverter<string>
{
	public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, string value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}
}
