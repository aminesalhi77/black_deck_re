using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DataLootEvent : DataLootStage, IDataLootEvent, IDataLootStage, IDataLoot
{
	[SerializeField]
	private int visibleLootCount;

	public int VisibleLootCount => 0;

	internal DataLootEvent(int staminaCost, int visibleLootCount, List<DataLootConfig> loot)
		: base(0, null)
	{
	}
}
