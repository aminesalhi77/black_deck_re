namespace System.Text.Json.Serialization.Converters;

internal sealed class IListConverter : JsonCollectionConverter<TCollection, Object>
{

	internal virtual Type RuntimeType
	{
		internal get { } //Length: 208
	}

	public IListConverter`1() { }

	internal virtual Type get_RuntimeType() { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}

