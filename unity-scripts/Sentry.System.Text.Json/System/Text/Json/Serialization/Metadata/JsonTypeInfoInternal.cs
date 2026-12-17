namespace System.Text.Json.Serialization.Metadata;

internal sealed class JsonTypeInfoInternal<T> : JsonTypeInfo<T>
{
	public JsonTypeInfoInternal(JsonSerializerOptions options)
		: base((Type)null, (JsonSerializerOptions)null)
	{
	}

	public JsonTypeInfoInternal(JsonSerializerOptions options, JsonCollectionInfoValues<T> collectionInfo, Func<JsonConverter<T>> converterCreator, object createObjectWithArgs = null, object addFunc = null)
		: base((Type)null, (JsonSerializerOptions)null)
	{
	}

	private void SetCreateObjectFunc(Func<T> createObjectFunc)
	{
	}
}
