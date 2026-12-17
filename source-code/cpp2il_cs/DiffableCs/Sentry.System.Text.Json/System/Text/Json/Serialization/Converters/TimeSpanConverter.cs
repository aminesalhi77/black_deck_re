namespace System.Text.Json.Serialization.Converters;

internal sealed class TimeSpanConverter : JsonConverter<TimeSpan>
{

	public TimeSpanConverter() { }

	public virtual void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options) { }

}

