namespace System.Text.Json.Serialization.Converters;

internal sealed class ObjectConverter : JsonConverter<object>
{
	public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}
}
