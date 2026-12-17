using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataOffersStateWeight
{
	[JsonProperty("w")]
	public float weight { get; private set; }

	[JsonProperty("s")]
	public long triggerDate { get; private set; }

	[JsonConstructor]
	private DataOffersStateWeight()
	{
	}

	public DataOffersStateWeight(float weight, long triggerTicks)
	{
	}
}
