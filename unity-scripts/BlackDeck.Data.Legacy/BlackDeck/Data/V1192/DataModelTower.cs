using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelTower
{
	[JsonProperty("a")]
	public bool IsActive;

	[JsonProperty("mp")]
	public int MaxProgress;

	[JsonProperty("lp")]
	public int LastProgress;

	[JsonProperty("mf")]
	public int MaxFloor;

	[JsonProperty("rt")]
	public int CheckpointRewardTaken;

	[JsonProperty("lt")]
	public Dictionary<int, DataModelTowerLoot> Loot { get; set; }
}
