using System.Collections;

namespace System.Text.Json.Serialization.Converters;

internal sealed class IDictionaryConverter<TDictionary> : JsonDictionaryConverter<TDictionary, string, object> where TDictionary : IDictionary
{
	internal override Type RuntimeType => null;

	protected internal override bool OnWriteResume(Utf8JsonWriter writer, TDictionary value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}
}
