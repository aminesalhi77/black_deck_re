using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public class DataModelAdRewards
{
	[JsonProperty("p")]
	public Dictionary<string, DataModelAdRewardsPlaceCategory> PlaceCategories { get; private set; }

	[JsonProperty("c")]
	public int Counter { get; private set; }

	[JsonConstructor]
	public DataModelAdRewards()
	{
	}
}
