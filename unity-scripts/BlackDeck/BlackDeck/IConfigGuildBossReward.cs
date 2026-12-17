using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGuildBossReward
{
	int ScoreMin { get; }

	string ChestMin { get; }

	int ScoreNormal { get; }

	string ChestNormal { get; }

	int ScoreGood { get; }

	string ChestGood { get; }

	int ScoreMax { get; }

	string ChestMax { get; }

	IReadOnlyList<int> Scores { get; }

	IReadOnlyList<string> Chests { get; }

	string GetChest(long score);
}
