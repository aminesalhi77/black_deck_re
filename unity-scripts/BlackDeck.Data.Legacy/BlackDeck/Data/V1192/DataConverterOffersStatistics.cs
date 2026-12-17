using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

public sealed class DataConverterOffersStatistics : JsonConverter<DataModelOffersStatistics>
{
	public override bool CanRead => false;

	public override bool CanWrite => false;

	public override void WriteJson(JsonWriter writer, DataModelOffersStatistics value, JsonSerializer serializer)
	{
	}

	public override DataModelOffersStatistics ReadJson(JsonReader reader, Type objectType, DataModelOffersStatistics existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
