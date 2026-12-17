namespace System.Text.Json.Serialization;

internal abstract class JsonDictionaryConverter : JsonDictionaryConverter<TDictionary>
{
	protected JsonConverter<TKey> _keyConverter; //Field offset: 0x0
	protected JsonConverter<TValue> _valueConverter; //Field offset: 0x0

	internal virtual Type ElementType
	{
		internal get { } //Length: 100
	}

	internal virtual Type KeyType
	{
		internal get { } //Length: 100
	}

	protected JsonDictionaryConverter`3() { }

	internal virtual Type get_ElementType() { }

	internal virtual Type get_KeyType() { }

	protected static JsonConverter<T> GetConverter(JsonTypeInfo typeInfo) { }

	internal virtual bool OnTryWrite(Utf8JsonWriter writer, TDictionary dictionary, JsonSerializerOptions options, ref WriteStack state) { }

}

