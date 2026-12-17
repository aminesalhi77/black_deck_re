using System;
using Newtonsoft.Json;

namespace BlackDeck;

public class ObscuredConverter : ObscuredConverterBase
{
	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
	{
	}

	public override object ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
	{
		return null;
	}
}
