using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DataLoots : IDataLoots
{
	[SerializeField]
	private List<DataLoot> loot;

	public IReadOnlyList<IDataLoot> Loot => null;

	internal DataLoots(List<DataLoot> loot)
	{
	}
}
