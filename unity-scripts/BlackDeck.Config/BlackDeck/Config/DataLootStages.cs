using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class DataLootStages : IDataLootStages
{
	[SerializeField]
	private List<DataLootStage> loots;

	public IReadOnlyList<IDataLootStage> Loots => null;

	public DataLootStages(List<DataLootStage> loots)
	{
	}
}
