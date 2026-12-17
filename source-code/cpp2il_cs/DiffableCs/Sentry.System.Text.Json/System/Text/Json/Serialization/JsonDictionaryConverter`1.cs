namespace System.Text.Json.Serialization;

internal abstract class JsonDictionaryConverter : JsonResumableConverter<TDictionary>
{

	internal virtual ConverterStrategy ConverterStrategy
	{
		internal get { } //Length: 8
	}

	protected JsonDictionaryConverter`1() { }

	internal virtual ConverterStrategy get_ConverterStrategy() { }

	protected private abstract bool OnWriteResume(Utf8JsonWriter writer, TDictionary dictionary, JsonSerializerOptions options, ref WriteStack state) { }

}

