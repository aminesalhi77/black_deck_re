namespace System.Text.Json.Serialization;

internal abstract class JsonResumableConverter<T> : JsonConverter<T>
{
	public sealed override bool HandleNull => false;

	public sealed override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
	{
	}
}
