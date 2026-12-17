namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "PVPConfig", menuName = "ScriptableObject/PVPConfig", order = 2)]
[Nullable(0)]
[NullableContext(1)]
internal class PVPConfig : BaseConfig, IConfigPVP, IAutoConfigurable
{
	[Header("PVP Config")]
	[SerializeField]
	private float minPowerMultiplier; //Field offset: 0x18
	[SerializeField]
	private float maxPowerMultiplier; //Field offset: 0x1C
	[SerializeField]
	[Space]
	private float lowerShiftLimit; //Field offset: 0x20
	[SerializeField]
	private float upperShiftLimit; //Field offset: 0x24
	[SerializeField]
	[Space]
	private int enemyIdsBufferCount; //Field offset: 0x28
	[SerializeField]
	private int ratingBottomLine; //Field offset: 0x2C
	[SerializeField]
	[Space]
	private List<Int32> leaguePoints; //Field offset: 0x30
	[SerializeField]
	private int startCups; //Field offset: 0x38
	[SerializeField]
	private int refreshCost; //Field offset: 0x3C
	[SerializeField]
	private List<ConfigArenaLeague> leagues; //Field offset: 0x40
	[SerializeField]
	private ConfigArenaLeagueDp[] arenaLeagueDps; //Field offset: 0x48
	[SerializeField]
	private int durationRanking; //Field offset: 0x50
	[SerializeField]
	private bool separateRanking; //Field offset: 0x54
	[SerializeField]
	private int separateRankingSeconds; //Field offset: 0x58
	[SerializeField]
	private int refreshHistoryCount; //Field offset: 0x5C
	[SerializeField]
	private int leagueLastCount; //Field offset: 0x60
	[SerializeField]
	private int maxLogsCount; //Field offset: 0x64
	[SerializeField]
	private int dailyLossesCount; //Field offset: 0x68
	[Header("PVP Bot deckpower")]
	[SerializeField]
	private float generateBotBasePower; //Field offset: 0x6C
	[SerializeField]
	private float generateBotTransitionValue; //Field offset: 0x70
	[SerializeField]
	private float firstMult; //Field offset: 0x74
	[SerializeField]
	private float secondMult; //Field offset: 0x78
	[Header("Arena")]
	[SerializeField]
	private int arenaRankingUpdateHours; //Field offset: 0x7C
	[SerializeField]
	private float enemiesRefreshDelay; //Field offset: 0x80
	[SerializeField]
	private string matchmakingStart; //Field offset: 0x88
	[SerializeField]
	private int matchmakingCount; //Field offset: 0x90
	[Header("Decks")]
	[SerializeField]
	private List<Int32> leaguesLevel; //Field offset: 0x98
	[SerializeField]
	private List<Int32> leaguesRating; //Field offset: 0xA0
	[SerializeField]
	private List<Double> leaguesPower; //Field offset: 0xA8
	[SerializeField]
	[Space]
	private List<String> userNames; //Field offset: 0xB0
	[SerializeField]
	private List<PVPFakeCardRarities> fakeCardRarities; //Field offset: 0xB8
	[SerializeField]
	private List<String> fakeSets; //Field offset: 0xC0
	[SerializeField]
	private float fakeLevelRandomFactor; //Field offset: 0xC8
	[SerializeField]
	private int fakeEquipmentLevelValue; //Field offset: 0xCC
	[SerializeField]
	private float fakeEquipmentLevelFactor; //Field offset: 0xD0
	[SerializeField]
	private float fakeEquipmentRarityFactor; //Field offset: 0xD4
	[SerializeField]
	private float fakeEquipmentRankFactor; //Field offset: 0xD8
	[Header("Loot")]
	[SerializeField]
	private DataLoots leaguesLoot; //Field offset: 0xE0

	public override IReadOnlyList<IConfigArenaLeagueDp> ArenaLeagueDps
	{
		 get { } //Length: 8
	}

	private override int BlackDeck.IConfigPVP.ArenaRankingUpdateHours
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigPVP.DurationRanking
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigPVP.EnemiesRefreshDelay
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigPVP.FirstMult
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigPVP.GenerateBotBasePower
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigPVP.GenerateBotTransitionValue
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigPVP.LeagueLastCount
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigPVP.RefreshCost
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigPVP.RefreshHistoryCount
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigPVP.SecondMult
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigPVP.SeparateRanking
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigPVP.SeparateRankingSeconds
	{
		private get { } //Length: 8
	}

	public override int DailyLossesCount
	{
		 get { } //Length: 8
	}

	public override int EnemyIdsBufferCount
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IPVPFakeCardRarities> FakeCardRarities
	{
		 get { } //Length: 8
	}

	public override float FakeEquipmentLevelFactor
	{
		 get { } //Length: 8
	}

	public override int FakeEquipmentLevelValue
	{
		 get { } //Length: 8
	}

	public override float FakeEquipmentRankFactor
	{
		 get { } //Length: 8
	}

	public override float FakeEquipmentRarityFactor
	{
		 get { } //Length: 8
	}

	public override float FakeLevelRandomFactor
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<String> FakeSets
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Int32> LeaguePoints
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigArenaLeague> Leagues
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Int32> LeaguesLevel
	{
		 get { } //Length: 8
	}

	public override IDataLoots LeaguesLoot
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Double> LeaguesPower
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Int32> LeaguesRating
	{
		 get { } //Length: 8
	}

	public override float LowerShiftLimit
	{
		 get { } //Length: 8
	}

	public override int MatchmakingCount
	{
		 get { } //Length: 8
	}

	public override string MatchmakingStart
	{
		 get { } //Length: 8
	}

	public override int MaxLogsCount
	{
		 get { } //Length: 8
	}

	public override float MaxPowerMultiplier
	{
		 get { } //Length: 8
	}

	public override float MinPowerMultiplier
	{
		 get { } //Length: 8
	}

	public override int RatingBottomLine
	{
		 get { } //Length: 8
	}

	public override int StartCups
	{
		 get { } //Length: 8
	}

	public override float UpperShiftLimit
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<String> UserNames
	{
		 get { } //Length: 8
	}

	public PVPConfig() { }

	private override int BlackDeck.IConfigPVP.get_ArenaRankingUpdateHours() { }

	private override int BlackDeck.IConfigPVP.get_DurationRanking() { }

	private override float BlackDeck.IConfigPVP.get_EnemiesRefreshDelay() { }

	private override float BlackDeck.IConfigPVP.get_FirstMult() { }

	private override float BlackDeck.IConfigPVP.get_GenerateBotBasePower() { }

	private override float BlackDeck.IConfigPVP.get_GenerateBotTransitionValue() { }

	private override int BlackDeck.IConfigPVP.get_LeagueLastCount() { }

	private override int BlackDeck.IConfigPVP.get_RefreshCost() { }

	private override int BlackDeck.IConfigPVP.get_RefreshHistoryCount() { }

	private override float BlackDeck.IConfigPVP.get_SecondMult() { }

	private override bool BlackDeck.IConfigPVP.get_SeparateRanking() { }

	private override int BlackDeck.IConfigPVP.get_SeparateRankingSeconds() { }

	public override IReadOnlyList<IConfigArenaLeagueDp> get_ArenaLeagueDps() { }

	public override int get_DailyLossesCount() { }

	public override int get_EnemyIdsBufferCount() { }

	public override IReadOnlyList<IPVPFakeCardRarities> get_FakeCardRarities() { }

	public override float get_FakeEquipmentLevelFactor() { }

	public override int get_FakeEquipmentLevelValue() { }

	public override float get_FakeEquipmentRankFactor() { }

	public override float get_FakeEquipmentRarityFactor() { }

	public override float get_FakeLevelRandomFactor() { }

	public override IReadOnlyList<String> get_FakeSets() { }

	public override IReadOnlyList<Int32> get_LeaguePoints() { }

	public override IReadOnlyList<IConfigArenaLeague> get_Leagues() { }

	public override IReadOnlyList<Int32> get_LeaguesLevel() { }

	public override IDataLoots get_LeaguesLoot() { }

	public override IReadOnlyList<Double> get_LeaguesPower() { }

	public override IReadOnlyList<Int32> get_LeaguesRating() { }

	public override float get_LowerShiftLimit() { }

	public override int get_MatchmakingCount() { }

	public override string get_MatchmakingStart() { }

	public override int get_MaxLogsCount() { }

	public override float get_MaxPowerMultiplier() { }

	public override float get_MinPowerMultiplier() { }

	public override int get_RatingBottomLine() { }

	public override int get_StartCups() { }

	public override float get_UpperShiftLimit() { }

	public override IReadOnlyList<String> get_UserNames() { }

	public override string GetArenaSeasonChest(Leagues league) { }

	public override Leagues GetLeague(int cups) { }

	public override IConfigArenaLeague GetLeague(Leagues league) { }

	public JToken GetServerJson(string type = null) { }

	public override void UpdateConfig(bool strict) { }

}

