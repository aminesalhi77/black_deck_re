namespace System.Text.Json.Serialization.Converters;

internal sealed class IDictionaryConverter : JsonDictionaryConverter<TDictionary, String, Object>
{

	internal virtual Type RuntimeType
	{
		internal get { } //Length: 208
	}

	public IDictionaryConverter`1() { }

	internal virtual Type get_RuntimeType() { }

	protected private virtual bool OnWriteResume(Utf8JsonWriter writer, TDictionary value, JsonSerializerOptions options, ref WriteStack state) { }

}

