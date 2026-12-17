namespace System.Text.Json.Serialization.Converters;

internal sealed class GuidConverter : JsonConverter<Guid>
{
	public override void Write(Utf8JsonWriter writer, Guid value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, Guid value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}
}
