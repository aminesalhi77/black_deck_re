namespace System.Text.Json.Serialization.Converters;

internal sealed class ByteArrayConverter : JsonConverter<byte[]>
{
	public override void Write(Utf8JsonWriter writer, byte[] value, JsonSerializerOptions options)
	{
	}
}
