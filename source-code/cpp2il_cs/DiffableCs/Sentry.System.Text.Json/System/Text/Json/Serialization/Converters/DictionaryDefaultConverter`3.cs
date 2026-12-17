namespace System.Text.Json.Serialization.Converters;

internal abstract class DictionaryDefaultConverter : JsonDictionaryConverter<TDictionary, TKey, TValue>
{

	internal virtual bool CanHaveIdMetadata
	{
		internal get { } //Length: 8
	}

	protected DictionaryDefaultConverter`3() { }

	internal virtual bool get_CanHaveIdMetadata() { }

	protected private virtual bool OnWriteResume(Utf8JsonWriter writer, TDictionary value, JsonSerializerOptions options, ref WriteStack state) { }

}

