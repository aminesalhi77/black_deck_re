using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

public sealed class DataConverterOfferStateWeight : JsonConverter<DataOffersStateWeight>
{
	public override bool CanRead => false;

	public override bool CanWrite => false;

	public override void WriteJson(JsonWriter writer, DataOffersStateWeight value, JsonSerializer serializer)
	{
	}

	public override DataOffersStateWeight ReadJson(JsonReader reader, Type objectType, DataOffersStateWeight existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
