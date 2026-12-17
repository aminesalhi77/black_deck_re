namespace System.Text.Json.Serialization.Converters;

internal class StackOrQueueConverter : JsonCollectionConverter<TCollection, Object>
{

	public StackOrQueueConverter`1() { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}

