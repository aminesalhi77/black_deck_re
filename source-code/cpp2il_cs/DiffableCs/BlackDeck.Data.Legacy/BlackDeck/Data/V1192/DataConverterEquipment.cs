namespace BlackDeck.Data.V1192;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class DataConverterEquipment : JsonConverter<DataModelEquipment>
{

	public virtual bool CanRead
	{
		 get { } //Length: 8
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 8
	}

	public DataConverterEquipment() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanWrite() { }

	public virtual DataModelEquipment ReadJson(JsonReader reader, Type objectType, DataModelEquipment existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, DataModelEquipment value, JsonSerializer serializer) { }

}

