namespace BlackDeck;

public class ParameterMatchmakingConfig
{
	public int EnemyAmount; //Field offset: 0x10
	public int RefreshHistoryCount; //Field offset: 0x14
	public int DailyLossesCount; //Field offset: 0x18
	public float MinRatingIncrementHard; //Field offset: 0x1C
	public float MaxRatingIncrementHard; //Field offset: 0x20
	public float MinDPIncrementHard; //Field offset: 0x24
	public float MaxDPIncrementHard; //Field offset: 0x28
	public float RatingStepHard; //Field offset: 0x2C
	public float DPStepHard; //Field offset: 0x30
	public float MinRatingIncrementMedium; //Field offset: 0x34
	public float MaxRatingIncrementMedium; //Field offset: 0x38
	public float MinDPMedium; //Field offset: 0x3C
	public float MaxDPMedium; //Field offset: 0x40
	public float RatingStepMedium; //Field offset: 0x44
	public float DPStepMedium; //Field offset: 0x48
	public float MinRatingDecrementEasy; //Field offset: 0x4C
	public float MaxRatingDecrementEasy; //Field offset: 0x50
	public float MinDPEasy; //Field offset: 0x54
	public float MaxDPEasy; //Field offset: 0x58
	public float RatingStepEasy; //Field offset: 0x5C
	public float DPStepEasy; //Field offset: 0x60

	public ParameterMatchmakingConfig() { }

}

