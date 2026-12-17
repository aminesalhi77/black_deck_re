using System;
using Newtonsoft.Json;

namespace Core5;

public sealed class JsonConverterList : JsonConverter<List>
{
	public override void WriteJson(JsonWriter writer, List? value, Newtonsoft.Json.JsonSerializer serializer)
	{
	}

	public override List ReadJson(JsonReader reader, Type objectType, List? existingValue, bool hasExistingValue, Newtonsoft.Json.JsonSerializer serializer)
	{
		return null;
	}
}
