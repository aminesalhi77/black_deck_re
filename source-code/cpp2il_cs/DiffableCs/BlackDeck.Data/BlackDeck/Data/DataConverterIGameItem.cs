namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class DataConverterIGameItem : JsonConverter<IDataModelItem>
{

	public DataConverterIGameItem() { }

	public virtual IDataModelItem ReadJson(JsonReader reader, Type objectType, IDataModelItem existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, IDataModelItem value, JsonSerializer serializer) { }

}

