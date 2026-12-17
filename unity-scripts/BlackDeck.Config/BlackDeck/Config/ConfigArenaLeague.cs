using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class ConfigArenaLeague : IConfigArenaLeague
{
	[FromCsv("League")]
	[SerializeField]
	internal DataTypes.Leagues league;

	[SerializeField]
	[FromCsv("Cups")]
	internal int cups;

	[FromCsv("Player Speed")]
	[SerializeField]
	internal int playerSpeed;

	[FromCsv("Player Shift")]
	[SerializeField]
	internal int playerShift;

	[SerializeField]
	[FromCsv("Player Curve Multiplier")]
	internal int playerCurveMultiplier;

	[FromCsv("MinRatingChange")]
	[SerializeField]
	internal int minRatingChange;

	[SerializeField]
	[FromCsv("WinMult")]
	internal float winMult;

	[SerializeField]
	[FromCsv("Deck Bonus")]
	internal int deckBonus;

	[SerializeField]
	[FromCsv("Enemies Count")]
	internal int enemiesCount;

	[SerializeField]
	[FromCsv("Min Rating Increment Hard")]
	internal float minRatingIncrementHard;

	[FromCsv("Max Rating Increment Hard")]
	[SerializeField]
	internal float maxRatingIncrementHard;

	[FromCsv("Min DP Increment Hard")]
	[SerializeField]
	internal float minDPIncrementHard;

	[FromCsv("Max DP Increment Hard")]
	[SerializeField]
	internal float maxDPIncrementHard;

	[SerializeField]
	[FromCsv("Rating Step Hard")]
	internal float ratingStepHard;

	[FromCsv("DP Step Hard")]
	[SerializeField]
	internal float dpStepHard;

	[FromCsv("Min Rating Increment Medium")]
	[SerializeField]
	internal float minRatingIncrementMedium;

	[SerializeField]
	[FromCsv("Max Rating Increment Medium")]
	internal float maxRatingIncrementMedium;

	[FromCsv("Min DP Medium")]
	[SerializeField]
	internal float minDPMedium;

	[SerializeField]
	[FromCsv("Max DP Medium")]
	internal float maxDPMedium;

	[FromCsv("Rating Step Medium")]
	[SerializeField]
	internal float ratingStepMedium;

	[FromCsv("DP Step Medium")]
	[SerializeField]
	internal float dpStepMedium;

	[SerializeField]
	[FromCsv("Min Rating Decrement Easy")]
	internal float minRatingDecrementEasy;

	[SerializeField]
	[FromCsv("Max Rating Decrement Easy")]
	internal float maxRatingDecrementEasy;

	[SerializeField]
	[FromCsv("Min DP Easy")]
	internal float minDPEasy;

	[SerializeField]
	[FromCsv("Max DP Easy")]
	internal float maxDPEasy;

	[FromCsv("Rating Step Easy")]
	[SerializeField]
	internal float ratingStepEasy;

	[SerializeField]
	[FromCsv("DP Step Easy")]
	internal float dpStepEasy;

	[FromCsv("Rank Search Step")]
	[SerializeField]
	internal int rankSearchStep;

	[FromCsv("LootPackageRanking")]
	[SerializeField]
	internal string lootPackageRanking;

	[FromCsv("LootPackageTop100")]
	[SerializeField]
	internal string lootPackageTop100;

	[FromCsv("MissionPrefix")]
	[SerializeField]
	internal string missionPrefix;

	[SerializeField]
	internal List<DataLootConfig> rewardWin;

	DataTypes.Leagues IConfigArenaLeague.League => DataTypes.Leagues.Unknown;

	int IConfigArenaLeague.Cups => 0;

	int IConfigArenaLeague.PlayerSpeed => 0;

	int IConfigArenaLeague.PlayerShift => 0;

	int IConfigArenaLeague.PlayerCurveMultiplier => 0;

	int IConfigArenaLeague.MinRatingChange => 0;

	float IConfigArenaLeague.WinMult => 0f;

	int IConfigArenaLeague.DeckBonus => 0;

	int IConfigArenaLeague.EnemiesCount => 0;

	int IConfigArenaLeague.RankSearchStep => 0;

	IReadOnlyList<IDataLootConfig> IConfigArenaLeague.RewardWin => null;

	string IConfigArenaLeague.MissionPrefix => null;

	string IConfigArenaLeague.LootPackageRanking => null;

	string IConfigArenaLeague.LootPackageTop100 => null;

	string IConfigArenaLeague.NameKey => null;

	float IConfigArenaLeague.MinRatingIncrementHard => 0f;

	float IConfigArenaLeague.MaxRatingIncrementHard => 0f;

	float IConfigArenaLeague.MinDPIncrementHard => 0f;

	float IConfigArenaLeague.MaxDPIncrementHard => 0f;

	float IConfigArenaLeague.RatingStepHard => 0f;

	float IConfigArenaLeague.DPStepHard => 0f;

	float IConfigArenaLeague.MinRatingIncrementMedium => 0f;

	float IConfigArenaLeague.MaxRatingIncrementMedium => 0f;

	float IConfigArenaLeague.MinDPMedium => 0f;

	float IConfigArenaLeague.MaxDPMedium => 0f;

	float IConfigArenaLeague.RatingStepMedium => 0f;

	float IConfigArenaLeague.DPStepMedium => 0f;

	float IConfigArenaLeague.MinRatingDecrementEasy => 0f;

	float IConfigArenaLeague.MaxRatingDecrementEasy => 0f;

	float IConfigArenaLeague.MinDPEasy => 0f;

	float IConfigArenaLeague.MaxDPEasy => 0f;

	float IConfigArenaLeague.RatingStepEasy => 0f;

	float IConfigArenaLeague.DPStepEasy => 0f;

	public ConfigArenaLeague(List<DataLootConfig> rewardWin)
	{
	}

	public void UpdateFrom(ConfigArenaLeague originalLeague)
	{
	}
}
