namespace System.Text.Json.Serialization.Converters;

internal class ObjectDefaultConverter<T> : JsonObjectConverter<T>
{
	internal override bool CanHaveIdMetadata => false;

	internal sealed override bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}
}
