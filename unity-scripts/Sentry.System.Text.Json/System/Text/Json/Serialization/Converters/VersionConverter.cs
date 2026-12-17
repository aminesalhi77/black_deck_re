namespace System.Text.Json.Serialization.Converters;

internal sealed class VersionConverter : JsonConverter<Version>
{
	public override void Write(Utf8JsonWriter writer, Version value, JsonSerializerOptions options)
	{
	}
}
