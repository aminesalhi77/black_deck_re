namespace Core5;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class JsonConverterValue : JsonConverter<Value>
{

	public JsonConverterValue() { }

	public virtual Value ReadJson(JsonReader reader, Type objectType, Value existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, Value value, JsonSerializer serializer) { }

}

