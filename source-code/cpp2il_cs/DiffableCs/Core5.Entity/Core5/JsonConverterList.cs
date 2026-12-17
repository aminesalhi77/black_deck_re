namespace Core5;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class JsonConverterList : JsonConverter<List>
{

	public JsonConverterList() { }

	public virtual List ReadJson(JsonReader reader, Type objectType, List existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, List value, JsonSerializer serializer) { }

}

