using System;
using Newtonsoft.Json;

namespace BlackDeck.Data;

public class DataConverterIGameItem : JsonConverter<IDataModelItem>
{
	public override void WriteJson(JsonWriter writer, IDataModelItem value, JsonSerializer serializer)
	{
	}

	public override IDataModelItem ReadJson(JsonReader reader, Type objectType, IDataModelItem existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
