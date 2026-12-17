namespace System.Text.Json.Serialization.Converters;

internal sealed class DateTimeConverter : JsonConverter<DateTime>
{
	public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}
}
