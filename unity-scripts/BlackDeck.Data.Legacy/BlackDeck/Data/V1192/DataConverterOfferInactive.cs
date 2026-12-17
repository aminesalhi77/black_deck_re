using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

public sealed class DataConverterOfferInactive : JsonConverter<DataModelOfferInactive>
{
	public override void WriteJson(JsonWriter writer, DataModelOfferInactive value, JsonSerializer serializer)
	{
	}

	public override DataModelOfferInactive ReadJson(JsonReader reader, Type objectType, DataModelOfferInactive existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
