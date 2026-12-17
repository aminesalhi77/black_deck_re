using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

public sealed class DataConverterMission : JsonConverter<DataModelMission>
{
	public override bool CanRead => false;

	public override bool CanWrite => false;

	public override void WriteJson(JsonWriter writer, DataModelMission? value, JsonSerializer serializer)
	{
	}

	public override DataModelMission ReadJson(JsonReader reader, Type objectType, DataModelMission? existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
