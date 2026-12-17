namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ColorConverter : JsonConverter
{

	public ColorConverter() { }

	public virtual bool CanConvert(Type objectType) { }

	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

