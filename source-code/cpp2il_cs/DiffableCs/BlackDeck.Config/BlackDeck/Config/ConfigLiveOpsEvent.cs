namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConfigLiveOpsEvent : IConfigLiveOpsEvent
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<MissionConfig, Boolean> <>9__122_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<MissionConfig, Int32> <>9__122_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <get_PointsLimit>b__122_0(MissionConfig m) { }

		[NullableContext(0)]
		internal int <get_PointsLimit>b__122_1(MissionConfig m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass130_0
	{
		[Nullable(0)]
		public IConfigLiveOps configLiveOps; //Field offset: 0x10

		public <>c__DisplayClass130_0() { }

		internal bool <IsPopUpBlocked>g__IsEventActive|0(string blockingEventId) { }

	}

	[FromCsv("%EventID")]
	[JsonIgnore]
	[SerializeField]
	internal string eventId; //Field offset: 0x10
	[FromCsv("Active")]
	[JsonProperty("isActive")]
	[SerializeField]
	internal bool active; //Field offset: 0x18
	[FromCsv("StartTime")]
	[JsonIgnore]
	[SerializeField]
	internal SerializableDateTimeUtc startTime; //Field offset: 0x20
	[FromCsv("Duration")]
	[JsonIgnore]
	[SerializeField]
	internal int duration; //Field offset: 0x28
	[FromCsv("AnnouncementTime")]
	[JsonIgnore]
	[SerializeField]
	internal int announcementTime; //Field offset: 0x2C
	[FromCsv("PostLeaderboardDuration")]
	[JsonIgnore]
	[SerializeField]
	internal int postLeaderboardDuration; //Field offset: 0x30
	[FromCsv("EventType")]
	[JsonIgnore]
	[SerializeField]
	internal LiveOpsEventType eventType; //Field offset: 0x34
	[FromCsv("GroupId")]
	[JsonIgnore]
	[SerializeField]
	internal string groupId; //Field offset: 0x38
	[FromCsv("IsGodsEvent")]
	[JsonIgnore]
	[SerializeField]
	internal bool isGodsEvent; //Field offset: 0x40
	[FromCsv("IsNewbieEvent")]
	[JsonIgnore]
	[SerializeField]
	internal bool isNewbieEvent; //Field offset: 0x41
	[FromCsv("ConfigTable")]
	[JsonIgnore]
	[SerializeField]
	internal string configTable; //Field offset: 0x48
	[FromCsv("MinActiveDay")]
	[JsonIgnore]
	[SerializeField]
	internal int minActiveDay; //Field offset: 0x50
	[FromCsv("MinRank")]
	[JsonIgnore]
	[SerializeField]
	internal int minRank; //Field offset: 0x54
	[FormerlySerializedAs("meataData")]
	[JsonIgnore]
	[SerializeField]
	internal ConfigLiveOpsEventMetaData metaData; //Field offset: 0x58
	[JsonIgnore]
	[SerializeField]
	internal List<ConfigRulesTableRow> rulesTable; //Field offset: 0x60
	[JsonIgnore]
	[SerializeField]
	internal List<ConfigLiveOpsLeaderboard> leaderboard; //Field offset: 0x68
	[JsonIgnore]
	[SerializeField]
	internal List<MissionConfig> missions; //Field offset: 0x70
	[JsonIgnore]
	[SerializeField]
	internal DataLootConfig loot; //Field offset: 0x78
	[JsonIgnore]
	[SerializeField]
	internal ConfigLiveOpsSummon summon; //Field offset: 0x80
	[JsonIgnore]
	[SerializeField]
	internal ConfigLiveOpsBattlePass battlePass; //Field offset: 0x88
	[JsonIgnore]
	[SerializeField]
	internal ConfigLiveOpsBotsTable botsTable; //Field offset: 0x90
	[JsonIgnore]
	[SerializeField]
	internal ConfigTempleRaiding templeRaiding; //Field offset: 0x98
	[JsonIgnore]
	[SerializeField]
	internal ConfigShop configShop; //Field offset: 0xA0
	[JsonIgnore]
	[SerializeField]
	internal ConfigTrophyRoad trophyRoad; //Field offset: 0xA8
	[JsonIgnore]
	[SerializeField]
	internal ConfigSeason season; //Field offset: 0xB0
	[JsonIgnore]
	[SerializeField]
	internal List<String> popUpBlockingEventIds; //Field offset: 0xB8
	private DateTime _announcementTime; //Field offset: 0xC0
	private DateTime _endTime; //Field offset: 0xC8
	private DateTime _calculatingResultsTime; //Field offset: 0xD0
	private DateTime _postLeaderboardTime; //Field offset: 0xD8
	private int _calculatingMinutes; //Field offset: 0xE0
	private IDataPlayer _playerData; //Field offset: 0xE8
	private Dictionary<String, MissionConfig> _missionsCache; //Field offset: 0xF0

	[JsonIgnore]
	public override DateTime AnnouncementTime
	{
		 get { } //Length: 240
	}

	[JsonIgnore]
	public override Color BackListImageColor
	{
		 get { } //Length: 32
	}

	[JsonIgnore]
	public override IConfigLiveOpsBattlePass BattlePassConfig
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IConfigLiveOpsBotsTable BotsTableConfig
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override DateTime CalculatingResultsTime
	{
		 get { } //Length: 360
	}

	[JsonIgnore]
	public override int Counter
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	private IReadOnlyDictionary<String, IDataModelLiveOps> DataModelLiveOps
	{
		private get { } //Length: 280
	}

	[JsonIgnore]
	public override DateTime EndTime
	{
		 get { } //Length: 760
	}

	[JsonProperty("dateEnd")]
	public long EndTimeLong
	{
		 get { } //Length: 232
	}

	[JsonIgnore]
	[Nullable(2)]
	public override string EventCurrencyCategory
	{
		[NullableContext(2)]
		 get { } //Length: 272
	}

	[JsonIgnore]
	public override ResourceType EventCurrencyResourceType
	{
		 get { } //Length: 272
	}

	[JsonIgnore]
	public override string EventIcon
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public override string EventId
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override string EventPointsIcon
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public override LiveOpsEventType EventType
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override bool Exist6StarsCard
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public override string GroupId
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsActive
	{
		 get { } //Length: 8
	}

	public override bool IsGodsEvent
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsNewbieEvent
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsTournament
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public override IReadOnlyList<IConfigLiveOpsLeaderboard> Leaderboard
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int LeaderboardSize
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public override string ListImage
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public override string LocalizationKey
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public override IDataLootConfig Loot
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int MinActiveDay
	{
		 get { } //Length: 44
	}

	[JsonIgnore]
	public override Leagues MinArenaLeague
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public override int MinDeckPower
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public override int MinRank
	{
		 get { } //Length: 44
	}

	[JsonIgnore]
	public override int MinStage
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public override IReadOnlyList<IConfigMission> Missions
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override float Multiplier
	{
		 get { } //Length: 28
	}

	[JsonProperty("pointsLimit")]
	public int PointsLimit
	{
		 get { } //Length: 624
	}

	[JsonIgnore]
	public override List<String> PopUpBlockingEventIds
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override string PopupImage
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public override DateTime PostLeaderboardTime
	{
		 get { } //Length: 364
	}

	[JsonIgnore]
	public override IReadOnlyList<IConfigRulesTableRow> RulesTable
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(2)]
	public override IConfigSeason Season
	{
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(2)]
	public override IConfigShop Shop
	{
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override string ShopEventId
	{
		 get { } //Length: 28
	}

	public override string SoftCurrency
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public override DateTime StartTime
	{
		 get { } //Length: 640
	}

	[JsonProperty("dateStart")]
	public long StartTimeLong
	{
		 get { } //Length: 232
	}

	public override string SubId
	{
		 get { } //Length: 64
	}

	[JsonIgnore]
	public override IConfigLiveOpsSummon SummonConfig
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override string SummonType
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public override IConfigTempleRaiding TempleRaiding
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(2)]
	public override IConfigTrophyRoad TrophyRoad
	{
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[JsonProperty("tryDelete")]
	public bool TryDelete
	{
		 get { } //Length: 216
	}

	public override int Version
	{
		 get { } //Length: 80
	}

	public ConfigLiveOpsEvent() { }

	public override DateTime get_AnnouncementTime() { }

	public override Color get_BackListImageColor() { }

	public override IConfigLiveOpsBattlePass get_BattlePassConfig() { }

	public override IConfigLiveOpsBotsTable get_BotsTableConfig() { }

	public override DateTime get_CalculatingResultsTime() { }

	public override int get_Counter() { }

	private IReadOnlyDictionary<String, IDataModelLiveOps> get_DataModelLiveOps() { }

	public override DateTime get_EndTime() { }

	public long get_EndTimeLong() { }

	[NullableContext(2)]
	public override string get_EventCurrencyCategory() { }

	public override ResourceType get_EventCurrencyResourceType() { }

	public override string get_EventIcon() { }

	public override string get_EventId() { }

	public override string get_EventPointsIcon() { }

	public override LiveOpsEventType get_EventType() { }

	public override bool get_Exist6StarsCard() { }

	public override string get_GroupId() { }

	public override bool get_IsActive() { }

	public override bool get_IsGodsEvent() { }

	public override bool get_IsNewbieEvent() { }

	public override bool get_IsTournament() { }

	public override IReadOnlyList<IConfigLiveOpsLeaderboard> get_Leaderboard() { }

	public override int get_LeaderboardSize() { }

	public override string get_ListImage() { }

	public override string get_LocalizationKey() { }

	public override IDataLootConfig get_Loot() { }

	public override int get_MinActiveDay() { }

	public override Leagues get_MinArenaLeague() { }

	public override int get_MinDeckPower() { }

	public override int get_MinRank() { }

	public override int get_MinStage() { }

	public override IReadOnlyList<IConfigMission> get_Missions() { }

	public override float get_Multiplier() { }

	public int get_PointsLimit() { }

	public override List<String> get_PopUpBlockingEventIds() { }

	public override string get_PopupImage() { }

	public override DateTime get_PostLeaderboardTime() { }

	public override IReadOnlyList<IConfigRulesTableRow> get_RulesTable() { }

	[NullableContext(2)]
	public override IConfigSeason get_Season() { }

	[NullableContext(2)]
	public override IConfigShop get_Shop() { }

	public override string get_ShopEventId() { }

	public override string get_SoftCurrency() { }

	public override DateTime get_StartTime() { }

	public long get_StartTimeLong() { }

	public override string get_SubId() { }

	public override IConfigLiveOpsSummon get_SummonConfig() { }

	public override string get_SummonType() { }

	public override IConfigTempleRaiding get_TempleRaiding() { }

	[NullableContext(2)]
	public override IConfigTrophyRoad get_TrophyRoad() { }

	public bool get_TryDelete() { }

	public override int get_Version() { }

	public override IConfigMission GetMission(string missionId) { }

	public void Initialize(IDataPlayer playerData, int calculatingMinutes) { }

	public override bool IsPopUpBlocked(IConfigLiveOps configLiveOps) { }

	public override void SetLiveOpsStartEndTime(string startTime, string endTime, int duration) { }

}

