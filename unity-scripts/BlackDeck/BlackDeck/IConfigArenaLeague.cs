using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigArenaLeague
{
	DataTypes.Leagues League { get; }

	int Cups { get; }

	int PlayerSpeed { get; }

	int PlayerShift { get; }

	int PlayerCurveMultiplier { get; }

	int MinRatingChange { get; }

	float WinMult { get; }

	int DeckBonus { get; }

	int EnemiesCount { get; }

	int RankSearchStep { get; }

	IReadOnlyList<IDataLootConfig> RewardWin { get; }

	string MissionPrefix { get; }

	string LootPackageRanking { get; }

	string LootPackageTop100 { get; }

	string NameKey { get; }

	float MinRatingIncrementHard { get; }

	float MaxRatingIncrementHard { get; }

	float MinDPIncrementHard { get; }

	float MaxDPIncrementHard { get; }

	float RatingStepHard { get; }

	float DPStepHard { get; }

	float MinRatingIncrementMedium { get; }

	float MaxRatingIncrementMedium { get; }

	float MinDPMedium { get; }

	float MaxDPMedium { get; }

	float RatingStepMedium { get; }

	float DPStepMedium { get; }

	float MinRatingDecrementEasy { get; }

	float MaxRatingDecrementEasy { get; }

	float MinDPEasy { get; }

	float MaxDPEasy { get; }

	float RatingStepEasy { get; }

	float DPStepEasy { get; }
}
