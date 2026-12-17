namespace System.Text.Json.Serialization.Converters;

internal sealed class ArrayConverter<TCollection, TElement> : IEnumerableDefaultConverter<TElement[], TElement>
{
	internal override bool CanHaveIdMetadata => false;

	protected override bool OnWriteResume(Utf8JsonWriter writer, TElement[] array, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}
}
