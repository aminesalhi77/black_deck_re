namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class ObscuredConverter : ObscuredConverterBase
{

	public ObscuredConverter() { }

	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

