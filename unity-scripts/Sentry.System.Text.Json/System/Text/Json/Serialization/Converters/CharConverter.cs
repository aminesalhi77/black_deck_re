namespace System.Text.Json.Serialization.Converters;

internal sealed class CharConverter : JsonConverter<char>
{
	public override void Write(Utf8JsonWriter writer, char value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, char value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}
}
