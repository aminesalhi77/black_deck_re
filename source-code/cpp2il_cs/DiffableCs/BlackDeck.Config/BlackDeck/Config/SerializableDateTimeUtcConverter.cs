namespace BlackDeck.Config;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class SerializableDateTimeUtcConverter : JsonConverter<SerializableDateTimeUtc>
{

	public SerializableDateTimeUtcConverter() { }

	public virtual SerializableDateTimeUtc ReadJson(JsonReader reader, Type objectType, SerializableDateTimeUtc existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, SerializableDateTimeUtc value, JsonSerializer serializer) { }

}

