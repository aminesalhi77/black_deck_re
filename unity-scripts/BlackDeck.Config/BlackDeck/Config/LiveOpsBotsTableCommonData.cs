using System;

namespace BlackDeck.Config;

[Serializable]
internal class LiveOpsBotsTableCommonData
{
	[FromCsv("%StartBotsPointsValue")]
	public int startBotsPointsValue;

	[FromCsv("StartValueCorrectionMin")]
	public float startValueCorrectionMin;

	[FromCsv("StartValueCorrectionMax")]
	public float startValueCorrectionMax;

	[FromCsv("ScreenOpenCorrectionMin")]
	public float screenOpenCorrectionMin;

	[FromCsv("ScreenOpenCorrectionMax")]
	public float screenOpenCorrectionMax;

	[FromCsv("GroupFillingStartPercent")]
	public float groupFillingStartPercent;

	[FromCsv("GroupFillingTime")]
	public int groupFillingTime;

	[FromCsv("LeaderboardRefreshTime")]
	public int leaderboardRefreshTime;

	[FromCsv("PointsValues")]
	public string pointsValues;

	[FromCsv("PointsWeights")]
	public string pointsWeights;
}
