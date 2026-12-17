using System;

namespace BlackDeck;

[Serializable]
public class ParameterMatchmakingConfig
{
	public int EnemyAmount;

	public int RefreshHistoryCount;

	public int DailyLossesCount;

	public float MinRatingIncrementHard;

	public float MaxRatingIncrementHard;

	public float MinDPIncrementHard;

	public float MaxDPIncrementHard;

	public float RatingStepHard;

	public float DPStepHard;

	public float MinRatingIncrementMedium;

	public float MaxRatingIncrementMedium;

	public float MinDPMedium;

	public float MaxDPMedium;

	public float RatingStepMedium;

	public float DPStepMedium;

	public float MinRatingDecrementEasy;

	public float MaxRatingDecrementEasy;

	public float MinDPEasy;

	public float MaxDPEasy;

	public float RatingStepEasy;

	public float DPStepEasy;
}
