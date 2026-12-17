using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataRootModelRewards
{
	[JsonProperty("DailyRewards")]
	public List<DataModelRewardsDaily> DailyRewards { get; private set; }

	[JsonProperty("AdRewards")]
	public DataModelAdRewards AdRewards { get; private set; }

	[JsonConstructor]
	public DataRootModelRewards()
	{
	}

	public DataRootModelRewards(IEnumerable<DataModelRewardsDaily> generateDailyRewards)
	{
	}
}
