using System;
using Newtonsoft.Json;

namespace Core5;

public sealed class JsonConverterValue : JsonConverter<Value>
{
	public override void WriteJson(JsonWriter writer, Value? value, Newtonsoft.Json.JsonSerializer serializer)
	{
	}

	public override Value ReadJson(JsonReader reader, Type objectType, Value? existingValue, bool hasExistingValue, Newtonsoft.Json.JsonSerializer serializer)
	{
		return null;
	}
}
