using System;

namespace BlackDeck;

public interface IConfigGuildWarMain
{
	DateTime WarCycleTime { get; }

	DateTime WarStartTime { get; }

	DateTime WarEndTime { get; }

	DateTime LeaderboardUpdateTime { get; }

	DateTime DailyRewardUpdateTime { get; }

	int Champions { get; }

	int MinChampsForWar { get; }

	int AttackCooldown { get; }

	int SlotPoints { get; }
}
