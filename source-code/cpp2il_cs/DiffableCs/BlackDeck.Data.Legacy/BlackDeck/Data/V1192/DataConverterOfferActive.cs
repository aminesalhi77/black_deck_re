namespace BlackDeck.Data.V1192;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class DataConverterOfferActive : JsonConverter<DataModelOfferActive>
{

	public virtual bool CanRead
	{
		 get { } //Length: 8
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 8
	}

	public DataConverterOfferActive() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanWrite() { }

	public virtual DataModelOfferActive ReadJson(JsonReader reader, Type objectType, DataModelOfferActive existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, DataModelOfferActive value, JsonSerializer serializer) { }

}

