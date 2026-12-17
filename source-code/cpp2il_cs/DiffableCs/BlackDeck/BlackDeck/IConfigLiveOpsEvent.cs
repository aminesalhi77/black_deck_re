namespace BlackDeck;

[NullableContext(1)]
public interface IConfigLiveOpsEvent
{

	public DateTime AnnouncementTime
	{
		 get { } //Length: 0
	}

	public Color BackListImageColor
	{
		 get { } //Length: 0
	}

	public IConfigLiveOpsBattlePass BattlePassConfig
	{
		 get { } //Length: 0
	}

	public IConfigLiveOpsBotsTable BotsTableConfig
	{
		 get { } //Length: 0
	}

	public DateTime CalculatingResultsTime
	{
		 get { } //Length: 0
	}

	public int Counter
	{
		 get { } //Length: 0
	}

	public DateTime EndTime
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public string EventCurrencyCategory
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public ResourceType EventCurrencyResourceType
	{
		 get { } //Length: 0
	}

	public string EventIcon
	{
		 get { } //Length: 0
	}

	public string EventId
	{
		 get { } //Length: 0
	}

	public string EventPointsIcon
	{
		 get { } //Length: 0
	}

	public LiveOpsEventType EventType
	{
		 get { } //Length: 0
	}

	public bool Exist6StarsCard
	{
		 get { } //Length: 0
	}

	public string GroupId
	{
		 get { } //Length: 0
	}

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public bool IsGodsEvent
	{
		 get { } //Length: 0
	}

	public bool IsNewbieEvent
	{
		 get { } //Length: 0
	}

	public bool IsTournament
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigLiveOpsLeaderboard> Leaderboard
	{
		 get { } //Length: 0
	}

	public int LeaderboardSize
	{
		 get { } //Length: 0
	}

	public string ListImage
	{
		 get { } //Length: 0
	}

	public string LocalizationKey
	{
		 get { } //Length: 0
	}

	public IDataLootConfig Loot
	{
		 get { } //Length: 0
	}

	public int MinActiveDay
	{
		 get { } //Length: 0
	}

	public Leagues MinArenaLeague
	{
		 get { } //Length: 0
	}

	public int MinDeckPower
	{
		 get { } //Length: 0
	}

	public int MinRank
	{
		 get { } //Length: 0
	}

	public int MinStage
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigMission> Missions
	{
		 get { } //Length: 0
	}

	public float Multiplier
	{
		 get { } //Length: 0
	}

	public List<String> PopUpBlockingEventIds
	{
		 get { } //Length: 0
	}

	public string PopupImage
	{
		 get { } //Length: 0
	}

	public DateTime PostLeaderboardTime
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigRulesTableRow> RulesTable
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public IConfigSeason Season
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	[Nullable(2)]
	public IConfigShop Shop
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public string ShopEventId
	{
		 get { } //Length: 0
	}

	public string SoftCurrency
	{
		 get { } //Length: 0
	}

	public DateTime StartTime
	{
		 get { } //Length: 0
	}

	public string SubId
	{
		 get { } //Length: 0
	}

	public IConfigLiveOpsSummon SummonConfig
	{
		 get { } //Length: 0
	}

	public string SummonType
	{
		 get { } //Length: 0
	}

	public IConfigTempleRaiding TempleRaiding
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public IConfigTrophyRoad TrophyRoad
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public int Version
	{
		 get { } //Length: 0
	}

	public DateTime get_AnnouncementTime() { }

	public Color get_BackListImageColor() { }

	public IConfigLiveOpsBattlePass get_BattlePassConfig() { }

	public IConfigLiveOpsBotsTable get_BotsTableConfig() { }

	public DateTime get_CalculatingResultsTime() { }

	public int get_Counter() { }

	public DateTime get_EndTime() { }

	[NullableContext(2)]
	public string get_EventCurrencyCategory() { }

	public ResourceType get_EventCurrencyResourceType() { }

	public string get_EventIcon() { }

	public string get_EventId() { }

	public string get_EventPointsIcon() { }

	public LiveOpsEventType get_EventType() { }

	public bool get_Exist6StarsCard() { }

	public string get_GroupId() { }

	public bool get_IsActive() { }

	public bool get_IsGodsEvent() { }

	public bool get_IsNewbieEvent() { }

	public bool get_IsTournament() { }

	public IReadOnlyList<IConfigLiveOpsLeaderboard> get_Leaderboard() { }

	public int get_LeaderboardSize() { }

	public string get_ListImage() { }

	public string get_LocalizationKey() { }

	public IDataLootConfig get_Loot() { }

	public int get_MinActiveDay() { }

	public Leagues get_MinArenaLeague() { }

	public int get_MinDeckPower() { }

	public int get_MinRank() { }

	public int get_MinStage() { }

	public IReadOnlyList<IConfigMission> get_Missions() { }

	public float get_Multiplier() { }

	public List<String> get_PopUpBlockingEventIds() { }

	public string get_PopupImage() { }

	public DateTime get_PostLeaderboardTime() { }

	public IReadOnlyList<IConfigRulesTableRow> get_RulesTable() { }

	[NullableContext(2)]
	public IConfigSeason get_Season() { }

	[NullableContext(2)]
	public IConfigShop get_Shop() { }

	public string get_ShopEventId() { }

	public string get_SoftCurrency() { }

	public DateTime get_StartTime() { }

	public string get_SubId() { }

	public IConfigLiveOpsSummon get_SummonConfig() { }

	public string get_SummonType() { }

	public IConfigTempleRaiding get_TempleRaiding() { }

	[NullableContext(2)]
	public IConfigTrophyRoad get_TrophyRoad() { }

	public int get_Version() { }

	public IConfigMission GetMission(string missionId) { }

	public bool IsPopUpBlocked(IConfigLiveOps configLiveOps) { }

	public void SetLiveOpsStartEndTime(string startTime, string endTime, int duration) { }

}

