namespace System.Text.Json.Serialization.Converters;

internal sealed class UnsupportedTypeConverter<T> : JsonConverter<T>
{
	public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
	{
	}
}
