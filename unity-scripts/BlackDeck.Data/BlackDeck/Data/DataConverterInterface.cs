using System;
using Newtonsoft.Json;

namespace BlackDeck.Data;

public class DataConverterInterface<TInterface, TImplementation> : JsonConverter where TInterface : class where TImplementation : class, TInterface
{
	public override bool CanConvert(Type objectType)
	{
		return false;
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}
}
