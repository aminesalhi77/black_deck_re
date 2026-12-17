namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class LiveOpsBotsTableCommonData
{
	[FromCsv("%StartBotsPointsValue")]
	public int startBotsPointsValue; //Field offset: 0x10
	[FromCsv("StartValueCorrectionMin")]
	public float startValueCorrectionMin; //Field offset: 0x14
	[FromCsv("StartValueCorrectionMax")]
	public float startValueCorrectionMax; //Field offset: 0x18
	[FromCsv("ScreenOpenCorrectionMin")]
	public float screenOpenCorrectionMin; //Field offset: 0x1C
	[FromCsv("ScreenOpenCorrectionMax")]
	public float screenOpenCorrectionMax; //Field offset: 0x20
	[FromCsv("GroupFillingStartPercent")]
	public float groupFillingStartPercent; //Field offset: 0x24
	[FromCsv("GroupFillingTime")]
	public int groupFillingTime; //Field offset: 0x28
	[FromCsv("LeaderboardRefreshTime")]
	public int leaderboardRefreshTime; //Field offset: 0x2C
	[FromCsv("PointsValues")]
	public string pointsValues; //Field offset: 0x30
	[FromCsv("PointsWeights")]
	public string pointsWeights; //Field offset: 0x38

	public LiveOpsBotsTableCommonData() { }

}

