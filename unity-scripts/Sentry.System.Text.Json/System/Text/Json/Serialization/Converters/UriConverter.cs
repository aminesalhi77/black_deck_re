namespace System.Text.Json.Serialization.Converters;

internal sealed class UriConverter : JsonConverter<Uri>
{
	public override void Write(Utf8JsonWriter writer, Uri value, JsonSerializerOptions options)
	{
	}
}
