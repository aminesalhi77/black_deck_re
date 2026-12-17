using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DungeonConfig : IDungeonConfig
{
	[SerializeField]
	internal DungeonConfigInfo info;

	[SerializeField]
	internal List<DataLootStage> dungeonParams;

	public string Id => null;

	public int RankUnlock => 0;

	public int InitialUnlock => 0;

	public int UnlockGems => 0;

	public int UnlockPeriod => 0;

	public IReadOnlyList<IDungeonDurationCycle> DurationCycles => null;

	public IReadOnlyList<IDataLootStage> DungeonParams => null;

	public string Icon => null;

	public string Image => null;

	public string Name => null;

	public string Description => null;
}
