namespace System.Text.Json.Serialization.Converters;

internal sealed class TimeSpanConverter : JsonConverter<TimeSpan>
{
	public override void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options)
	{
	}
}
