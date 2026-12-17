using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class ConfigLiveOpsLeaderboard : IConfigLiveOpsLeaderboard
{
	[SerializeField]
	[FromCsv("%LeaderboardMinPosition")]
	internal int minPosition;

	[SerializeField]
	[FromCsv("LeaderboardMaxPosition")]
	internal int maxPosition;

	[SerializeField]
	internal List<DataLootConfig> loot;

	public int MinPosition => 0;

	public int MaxPosition => 0;

	public IReadOnlyList<IDataLootConfig> Loot => null;
}
