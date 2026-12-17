namespace System.Text.Json.Serialization;

internal abstract class JsonCollectionConverter : JsonResumableConverter<TCollection>
{

	internal virtual ConverterStrategy ConverterStrategy
	{
		internal get { } //Length: 8
	}

	internal virtual Type ElementType
	{
		internal get { } //Length: 100
	}

	protected JsonCollectionConverter`2() { }

	internal virtual ConverterStrategy get_ConverterStrategy() { }

	internal virtual Type get_ElementType() { }

	protected static JsonConverter<TElement> GetElementConverter(ref WriteStack state) { }

	internal virtual bool OnTryWrite(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

	protected abstract bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}

