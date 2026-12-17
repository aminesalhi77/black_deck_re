namespace System.Text.Json.Serialization.Converters;

internal sealed class DateTimeOffsetConverter : JsonConverter<DateTimeOffset>
{
	public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}
}
