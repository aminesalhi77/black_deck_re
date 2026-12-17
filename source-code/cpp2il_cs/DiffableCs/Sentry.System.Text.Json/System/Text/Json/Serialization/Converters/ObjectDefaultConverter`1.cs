namespace System.Text.Json.Serialization.Converters;

internal class ObjectDefaultConverter : JsonObjectConverter<T>
{

	internal virtual bool CanHaveIdMetadata
	{
		internal get { } //Length: 8
	}

	public ObjectDefaultConverter`1() { }

	internal virtual bool get_CanHaveIdMetadata() { }

	internal virtual bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state) { }

}

