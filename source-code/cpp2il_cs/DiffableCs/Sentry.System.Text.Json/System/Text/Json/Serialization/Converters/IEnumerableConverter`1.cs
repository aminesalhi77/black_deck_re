namespace System.Text.Json.Serialization.Converters;

internal sealed class IEnumerableConverter : JsonCollectionConverter<TCollection, Object>
{

	internal virtual Type RuntimeType
	{
		internal get { } //Length: 108
	}

	public IEnumerableConverter`1() { }

	internal virtual Type get_RuntimeType() { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}

