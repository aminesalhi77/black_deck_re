namespace System.Text.Json.Serialization.Converters;

internal abstract class IEnumerableDefaultConverter : JsonCollectionConverter<TCollection, TElement>
{

	internal virtual bool CanHaveIdMetadata
	{
		internal get { } //Length: 8
	}

	protected IEnumerableDefaultConverter`2() { }

	internal virtual bool get_CanHaveIdMetadata() { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}

