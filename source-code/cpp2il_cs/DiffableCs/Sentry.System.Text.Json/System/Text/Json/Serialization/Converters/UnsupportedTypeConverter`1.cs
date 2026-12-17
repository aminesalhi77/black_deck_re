namespace System.Text.Json.Serialization.Converters;

internal sealed class UnsupportedTypeConverter : JsonConverter<T>
{

	public UnsupportedTypeConverter`1() { }

	public virtual void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

}

