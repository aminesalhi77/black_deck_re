using System;
using Newtonsoft.Json;

namespace Core5;

public sealed class JsonConverterEntity : JsonConverter<Entity>
{
	public override void WriteJson(JsonWriter writer, Entity? value, Newtonsoft.Json.JsonSerializer serializer)
	{
	}

	public override Entity ReadJson(JsonReader reader, Type objectType, Entity? existingValue, bool hasExistingValue, Newtonsoft.Json.JsonSerializer serializer)
	{
		return null;
	}
}
