using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelArena
{
	int Cups { get; }

	DataTypes.Leagues League { get; }

	int Position { get; }

	IDataModelArenaPlayer ActiveEnemy { get; }

	int StartsCount { get; }

	bool IsLeaguesChanged { get; }

	int RankingLeague { get; }

	IReadOnlyList<IDataModelArenaPlayer> Leaderboard { get; }

	Dictionary<string, NetworkGuildInfo> GuildsShortInfo { get; }

	string ListId { get; }

	string LeagueSeasonChestId { get; }

	IReadOnlyList<string> WinHistory { get; }

	IReadOnlyList<DataTypes.Leagues> UnclaimedRewards { get; }

	int CrystalLeagueRewardPosition { get; }

	long LastBattleTimestamp { get; }

	IReadOnlyDictionary<int, DataTypes.Leagues> CompletedMissionsLeagues { get; }

	IReadOnlyDictionary<int, DataTypes.Leagues> UnclaimedMissionsRewards { get; }

	bool IsValidDeckCards(IReadOnlyList<IDataModelCard> cards);
}
