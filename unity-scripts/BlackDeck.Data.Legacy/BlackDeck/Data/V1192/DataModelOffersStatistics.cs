using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelOffersStatistics
{
	[JsonProperty("time")]
	public long time { get; private set; }

	[JsonProperty("value")]
	public int value { get; private set; }

	[JsonConstructor]
	private DataModelOffersStatistics()
	{
	}

	public DataModelOffersStatistics(long rawTicks, int value)
	{
	}
}
