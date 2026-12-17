using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IConfigGuildWar
{
	IConfigGuildWarMain Main { get; }

	IReadOnlyList<IConfigGuildWarLeague> Leagues { get; }

	IReadOnlyList<IConfigGuildWarReward> Rewards { get; }

	IReadOnlyList<IConfigGuildWarMapLocation> Locations { get; }

	Color WinColor { get; }

	Color LossColor { get; }

	Color DrawColor { get; }

	string WinColorHex { get; }

	string LossColorHex { get; }

	int TotalDaysInSeason { get; }

	int MaxSeasonsCount { get; }

	int MinDaysForSeasonReward { get; }

	int EnergyCost { get; }

	int MvpPlacesCount { get; }

	bool IsForceTwoDecks { get; }

	bool IsLockPreviousWeekTab { get; }

	int MaxAttacksCount { get; }

	string GetLeagueSpriteName(ConfigEnums.GuildWarLeague league);

	IReadOnlyList<IDataLootConfig> GetGuildDailyLootConfig(ConfigEnums.GuildWarLeague league, ConfigEnums.GuildWarReward rewardType);

	IReadOnlyList<IDataLootConfig> GetGuildDailyMvpLootConfig(ConfigEnums.GuildWarLeague league, bool isAttack, int position);

	IReadOnlyList<IConfigGuildWarReward> GetGuildWeeklyRewardConfig(ConfigEnums.GuildWarLeague league);

	IReadOnlyList<IDataLootConfig> GetGuildWeeklyLootConfig(ConfigEnums.GuildWarLeague league, int position);

	IConfigGuildWarLeague GetLeagueConfig(ConfigEnums.GuildWarLeague league);

	IReadOnlyList<IConfigGuildWarReward> GetMvpRewardConfig(ConfigEnums.GuildWarLeague league, ConfigEnums.GuildWarReward rewardType);

	IConfigGuildWarMapLocation GetMapLocation(ConfigEnums.GuildWarPosition position);
}
