using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelRewardsDaily
{
	[JsonProperty("d")]
	public int Day { get; private set; }

	[JsonProperty("r")]
	public List<DataModelItem> Rewards { get; private set; }

	public DataModelRewardsDaily()
	{
	}

	public DataModelRewardsDaily(int day, IEnumerable<DataModelItem> rewards)
	{
	}
}
