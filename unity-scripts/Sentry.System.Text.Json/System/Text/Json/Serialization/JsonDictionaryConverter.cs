using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization;

internal abstract class JsonDictionaryConverter<TDictionary> : JsonResumableConverter<TDictionary>
{
	internal sealed override ConverterStrategy ConverterStrategy => ConverterStrategy.None;

	protected internal abstract bool OnWriteResume(Utf8JsonWriter writer, TDictionary dictionary, JsonSerializerOptions options, ref WriteStack state);
}
internal abstract class JsonDictionaryConverter<TDictionary, TKey, TValue> : JsonDictionaryConverter<TDictionary>
{
	protected JsonConverter<TKey> _keyConverter;

	protected JsonConverter<TValue> _valueConverter;

	internal override Type ElementType => null;

	internal override Type KeyType => null;

	protected static JsonConverter<T> GetConverter<T>(JsonTypeInfo typeInfo)
	{
		return null;
	}

	internal sealed override bool OnTryWrite(Utf8JsonWriter writer, TDictionary dictionary, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}
}
