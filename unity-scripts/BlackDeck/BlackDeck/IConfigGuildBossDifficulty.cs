using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IConfigGuildBossDifficulty
{
	IStageCardsConfig BossCard { get; }

	ConfigEnums.GuildBossDifficulty Difficulty { get; }

	int BossHp { get; }

	string CardPoolTag { get; }

	Color Color { get; }

	IReadOnlyList<IConfigGuildBossCard> Cards { get; }

	IConfigGuildBossReward Reward { get; }

	IConfigGuildBossCard GetRandomCard(IReadOnlyList<string> cardNames);
}
