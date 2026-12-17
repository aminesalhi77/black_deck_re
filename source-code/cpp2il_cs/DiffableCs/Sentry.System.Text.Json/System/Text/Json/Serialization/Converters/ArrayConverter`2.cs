namespace System.Text.Json.Serialization.Converters;

internal sealed class ArrayConverter : IEnumerableDefaultConverter<TElement[], TElement>
{

	internal virtual bool CanHaveIdMetadata
	{
		internal get { } //Length: 8
	}

	public ArrayConverter`2() { }

	internal virtual bool get_CanHaveIdMetadata() { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, TElement[] array, JsonSerializerOptions options, ref WriteStack state) { }

}

