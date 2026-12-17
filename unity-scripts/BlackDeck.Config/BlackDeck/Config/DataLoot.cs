using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DataLoot : IDataLoot
{
	[SerializeField]
	protected List<DataLootConfig> loot;

	[JsonProperty("loot")]
	public IReadOnlyList<IDataLootConfig> Loot => null;

	internal DataLoot(List<DataLootConfig> loot)
	{
	}
}
