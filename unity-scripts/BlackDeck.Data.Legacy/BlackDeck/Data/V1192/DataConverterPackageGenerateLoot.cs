using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

public class DataConverterPackageGenerateLoot : JsonConverter<PackageGenerateLoot>
{
	public override bool CanRead => false;

	public override bool CanWrite => false;

	public override void WriteJson(JsonWriter writer, PackageGenerateLoot value, JsonSerializer serializer)
	{
	}

	public override PackageGenerateLoot ReadJson(JsonReader reader, Type objectType, PackageGenerateLoot existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
