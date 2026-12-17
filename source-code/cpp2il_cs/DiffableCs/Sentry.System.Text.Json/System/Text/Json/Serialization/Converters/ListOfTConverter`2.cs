namespace System.Text.Json.Serialization.Converters;

internal sealed class ListOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{

	public ListOfTConverter`2() { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}

