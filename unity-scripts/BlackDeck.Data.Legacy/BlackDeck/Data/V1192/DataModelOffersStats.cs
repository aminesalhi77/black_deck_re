using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelOffersStats
{
	[JsonProperty("missed")]
	public int missed { get; private set; }

	[JsonProperty("bought")]
	public int bought { get; private set; }

	[JsonConstructor]
	public DataModelOffersStats()
	{
	}

	public DataModelOffersStats(int bought, int missed)
	{
	}
}
