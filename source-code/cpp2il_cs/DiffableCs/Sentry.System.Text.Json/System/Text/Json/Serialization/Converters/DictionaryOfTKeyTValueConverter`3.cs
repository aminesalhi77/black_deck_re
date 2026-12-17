namespace System.Text.Json.Serialization.Converters;

internal sealed class DictionaryOfTKeyTValueConverter : DictionaryDefaultConverter<TCollection, TKey, TValue>
{

	public DictionaryOfTKeyTValueConverter`3() { }

	protected private virtual bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}

