using System;
using Newtonsoft.Json;

namespace BlackDeck.Data;

public class DataConverterGameItem : JsonConverter<DataModelItem>
{
	public override bool CanRead => false;

	public override bool CanWrite => false;

	public override void WriteJson(JsonWriter writer, DataModelItem value, JsonSerializer serializer)
	{
	}

	public override DataModelItem ReadJson(JsonReader reader, Type objectType, DataModelItem existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
