using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

public sealed class DataConverterEquipment : JsonConverter<DataModelEquipment>
{
	public override bool CanRead => false;

	public override bool CanWrite => false;

	public override void WriteJson(JsonWriter writer, DataModelEquipment value, JsonSerializer serializer)
	{
	}

	public override DataModelEquipment ReadJson(JsonReader reader, Type objectType, DataModelEquipment existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
