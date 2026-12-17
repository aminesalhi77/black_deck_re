using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

public class DataConverterRewardsDaily : JsonConverter<DataModelRewardsDaily>
{
	public override bool CanRead => false;

	public override bool CanWrite => false;

	public override void WriteJson(JsonWriter writer, DataModelRewardsDaily value, JsonSerializer serializer)
	{
	}

	public override DataModelRewardsDaily ReadJson(JsonReader reader, Type objectType, DataModelRewardsDaily existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
