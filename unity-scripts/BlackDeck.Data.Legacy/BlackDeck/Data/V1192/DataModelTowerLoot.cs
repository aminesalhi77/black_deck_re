using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelTowerLoot
{
	[JsonProperty("g")]
	public List<DataModelItem> GoldReward { get; private set; }

	[JsonProperty("r")]
	public List<DataModelItem> ChestReward { get; private set; }

	[JsonProperty("f")]
	public List<DataModelItem> ChestFinalReward { get; private set; }

	[JsonProperty("p")]
	public List<DataModelItem> CheckPointReward { get; private set; }

	[JsonConstructor]
	public DataModelTowerLoot()
	{
	}

	public DataModelTowerLoot(IReadOnlyList<DataModelItem> goldRewards, IReadOnlyList<DataModelItem> chestRewards, IReadOnlyList<DataModelItem> chestFinalRewards, IReadOnlyList<DataModelItem> chestPointRewards)
	{
	}
}
