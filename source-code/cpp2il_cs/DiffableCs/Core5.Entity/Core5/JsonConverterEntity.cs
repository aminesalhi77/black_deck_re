namespace Core5;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class JsonConverterEntity : JsonConverter<Entity>
{

	public JsonConverterEntity() { }

	public virtual Entity ReadJson(JsonReader reader, Type objectType, Entity existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, Entity value, JsonSerializer serializer) { }

}

