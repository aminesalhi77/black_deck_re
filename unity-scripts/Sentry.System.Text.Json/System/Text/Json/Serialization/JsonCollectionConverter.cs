namespace System.Text.Json.Serialization;

internal abstract class JsonCollectionConverter<TCollection, TElement> : JsonResumableConverter<TCollection>
{
	internal sealed override ConverterStrategy ConverterStrategy => ConverterStrategy.None;

	internal override Type ElementType => null;

	protected static JsonConverter<TElement> GetElementConverter(ref WriteStack state)
	{
		return null;
	}

	internal override bool OnTryWrite(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	protected abstract bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state);
}
