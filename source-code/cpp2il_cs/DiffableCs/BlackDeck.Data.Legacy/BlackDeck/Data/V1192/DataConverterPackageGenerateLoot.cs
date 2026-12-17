namespace BlackDeck.Data.V1192;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class DataConverterPackageGenerateLoot : JsonConverter<PackageGenerateLoot>
{

	public virtual bool CanRead
	{
		 get { } //Length: 8
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 8
	}

	public DataConverterPackageGenerateLoot() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanWrite() { }

	public virtual PackageGenerateLoot ReadJson(JsonReader reader, Type objectType, PackageGenerateLoot existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, PackageGenerateLoot value, JsonSerializer serializer) { }

}

