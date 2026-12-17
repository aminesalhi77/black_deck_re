namespace System.Text.Json.Serialization.Converters;

internal sealed class ByteArrayConverter : JsonConverter<Byte[]>
{

	public ByteArrayConverter() { }

	public virtual void Write(Utf8JsonWriter writer, Byte[] value, JsonSerializerOptions options) { }

}

