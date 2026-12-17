namespace System.Text.Json.Serialization.Converters;

internal sealed class UriConverter : JsonConverter<Uri>
{

	public UriConverter() { }

	public virtual void Write(Utf8JsonWriter writer, Uri value, JsonSerializerOptions options) { }

}

