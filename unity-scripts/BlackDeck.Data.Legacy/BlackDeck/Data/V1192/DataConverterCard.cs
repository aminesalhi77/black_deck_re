using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

public class DataConverterCard : JsonConverter<DataModelCard>
{
	public override bool CanRead => false;

	public override bool CanWrite => false;

	public override void WriteJson(JsonWriter writer, DataModelCard value, JsonSerializer serializer)
	{
	}

	public override DataModelCard ReadJson(JsonReader reader, Type objectType, DataModelCard existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
