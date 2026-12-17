namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class LiveOpsBattlePassCommonData
{
	[FromCsv("BackgroundColor")]
	[SerializeField]
	public Color backgroundColor; //Field offset: 0x10
	[FromCsv("DefaultOfferId")]
	[SerializeField]
	public string defaultOfferId; //Field offset: 0x20
	[FromCsv("PremiumOfferId")]
	[SerializeField]
	public string premiumOfferId; //Field offset: 0x28
	[FromCsv("LevelExp")]
	[SerializeField]
	public int levelExp; //Field offset: 0x30
	[FromCsv("FirstBonusLevel")]
	[SerializeField]
	public int firstBonusLevel; //Field offset: 0x34
	[FromCsv("BonusLevelRepeat")]
	[SerializeField]
	public int bonusLevelRepeat; //Field offset: 0x38
	[FromCsv("AdsCooldown")]
	[SerializeField]
	public long adsCooldown; //Field offset: 0x40
	[FromCsv("AdsViewExp")]
	[SerializeField]
	public int adsViewExp; //Field offset: 0x48
	[FromCsv("LevelUnlockPrice")]
	[SerializeField]
	public int levelUnlockPrice; //Field offset: 0x4C
	[FromCsv("LevelsUnlockPrice5")]
	[SerializeField]
	public int levelsUnlockPrice5; //Field offset: 0x50
	[FromCsv("LevelsUnlockPrice10")]
	[SerializeField]
	public int levelsUnlockPrice10; //Field offset: 0x54

	public LiveOpsBattlePassCommonData() { }

}

