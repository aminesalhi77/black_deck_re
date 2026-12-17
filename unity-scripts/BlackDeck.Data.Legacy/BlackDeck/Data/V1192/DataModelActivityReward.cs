using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelActivityReward
{
	[JsonProperty("r")]
	public List<DataModelItem> Rewards;

	[JsonProperty("c")]
	public bool IsClaim;

	[JsonConstructor]
	public DataModelActivityReward()
	{
	}

	public DataModelActivityReward(IReadOnlyList<DataModelItem> rewards, bool isClaim)
	{
	}
}
