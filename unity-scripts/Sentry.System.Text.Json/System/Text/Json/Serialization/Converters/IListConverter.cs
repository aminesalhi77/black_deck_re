using System.Collections;

namespace System.Text.Json.Serialization.Converters;

internal sealed class IListConverter<TCollection> : JsonCollectionConverter<TCollection, object> where TCollection : IList
{
	internal override Type RuntimeType => null;

	protected override bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}
}
