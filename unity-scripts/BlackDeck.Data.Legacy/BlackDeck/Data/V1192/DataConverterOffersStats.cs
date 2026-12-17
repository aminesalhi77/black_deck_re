using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

public sealed class DataConverterOffersStats : JsonConverter<DataModelOffersStats>
{
	public override void WriteJson(JsonWriter writer, DataModelOffersStats value, JsonSerializer serializer)
	{
	}

	public override DataModelOffersStats ReadJson(JsonReader reader, Type objectType, DataModelOffersStats existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
