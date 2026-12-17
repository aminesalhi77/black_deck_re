using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigPVP
{
	float MinPowerMultiplier { get; }

	float MaxPowerMultiplier { get; }

	float LowerShiftLimit { get; }

	float UpperShiftLimit { get; }

	int EnemyIdsBufferCount { get; }

	int RatingBottomLine { get; }

	IReadOnlyList<int> LeaguePoints { get; }

	IReadOnlyList<IConfigArenaLeague> Leagues { get; }

	IReadOnlyList<IConfigArenaLeagueDp> ArenaLeagueDps { get; }

	IReadOnlyList<int> LeaguesLevel { get; }

	IReadOnlyList<double> LeaguesPower { get; }

	IReadOnlyList<string> UserNames { get; }

	IReadOnlyList<int> LeaguesRating { get; }

	IReadOnlyList<IPVPFakeCardRarities> FakeCardRarities { get; }

	IReadOnlyList<string> FakeSets { get; }

	float FakeLevelRandomFactor { get; }

	int FakeEquipmentLevelValue { get; }

	float FakeEquipmentLevelFactor { get; }

	float FakeEquipmentRarityFactor { get; }

	float FakeEquipmentRankFactor { get; }

	IDataLoots LeaguesLoot { get; }

	int StartCups { get; }

	int DurationRanking { get; }

	int RefreshHistoryCount { get; }

	int RefreshCost { get; }

	int LeagueLastCount { get; }

	int DailyLossesCount { get; }

	int MaxLogsCount { get; }

	float GenerateBotBasePower { get; }

	float GenerateBotTransitionValue { get; }

	float FirstMult { get; }

	float SecondMult { get; }

	int ArenaRankingUpdateHours { get; }

	float EnemiesRefreshDelay { get; }

	bool SeparateRanking { get; }

	int SeparateRankingSeconds { get; }

	string MatchmakingStart { get; }

	int MatchmakingCount { get; }

	IConfigArenaLeague GetLeague(DataTypes.Leagues league);

	string GetArenaSeasonChest(DataTypes.Leagues league);

	DataTypes.Leagues GetLeague(int cups);
}
