using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

public sealed class DataConverterOfferActive : JsonConverter<DataModelOfferActive>
{
	public override bool CanRead => false;

	public override bool CanWrite => false;

	public override void WriteJson(JsonWriter writer, DataModelOfferActive value, JsonSerializer serializer)
	{
	}

	public override DataModelOfferActive ReadJson(JsonReader reader, Type objectType, DataModelOfferActive existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
