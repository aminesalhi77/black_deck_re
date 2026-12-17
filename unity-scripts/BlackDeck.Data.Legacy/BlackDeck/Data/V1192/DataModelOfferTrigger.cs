using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelOfferTrigger
{
	[JsonProperty("Id")]
	public string id { get; private set; }

	[JsonProperty("trigger")]
	public long trigger { get; private set; }

	[JsonConstructor]
	public DataModelOfferTrigger()
	{
	}

	public DataModelOfferTrigger(string id, long ticks)
	{
	}
}
