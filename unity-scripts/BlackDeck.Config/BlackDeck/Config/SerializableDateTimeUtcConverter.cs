using System;
using Newtonsoft.Json;

namespace BlackDeck.Config;

public class SerializableDateTimeUtcConverter : JsonConverter<SerializableDateTimeUtc>
{
	public override void WriteJson(JsonWriter writer, SerializableDateTimeUtc? value, JsonSerializer serializer)
	{
	}

	public override SerializableDateTimeUtc ReadJson(JsonReader reader, Type objectType, SerializableDateTimeUtc? existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
