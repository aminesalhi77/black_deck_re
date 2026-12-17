using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

public sealed class DataConverterOfferTrigger : JsonConverter<DataModelOfferTrigger>
{
	public override void WriteJson(JsonWriter writer, DataModelOfferTrigger value, JsonSerializer serializer)
	{
	}

	public override DataModelOfferTrigger ReadJson(JsonReader reader, Type objectType, DataModelOfferTrigger existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
