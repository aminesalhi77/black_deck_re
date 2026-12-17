namespace BlackDeck.Data.V1192;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class DataConverterCard : JsonConverter<DataModelCard>
{

	public virtual bool CanRead
	{
		 get { } //Length: 8
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 8
	}

	public DataConverterCard() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanWrite() { }

	public virtual DataModelCard ReadJson(JsonReader reader, Type objectType, DataModelCard existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, DataModelCard value, JsonSerializer serializer) { }

}

