namespace BlackDeck.Data.V1192;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class DataConverterOfferStateWeight : JsonConverter<DataOffersStateWeight>
{

	public virtual bool CanRead
	{
		 get { } //Length: 8
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 8
	}

	public DataConverterOfferStateWeight() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanWrite() { }

	public virtual DataOffersStateWeight ReadJson(JsonReader reader, Type objectType, DataOffersStateWeight existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, DataOffersStateWeight value, JsonSerializer serializer) { }

}

