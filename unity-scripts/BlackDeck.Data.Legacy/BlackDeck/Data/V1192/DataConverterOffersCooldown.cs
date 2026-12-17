using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

public sealed class DataConverterOffersCooldown : JsonConverter<DataModelOffersCooldown>
{
	public override void WriteJson(JsonWriter writer, DataModelOffersCooldown value, JsonSerializer serializer)
	{
	}

	public override DataModelOffersCooldown ReadJson(JsonReader reader, Type objectType, DataModelOffersCooldown existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
