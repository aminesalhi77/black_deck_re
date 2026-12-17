namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelMainBefore : DataRootModelBase
{
	[JsonProperty("Rank")]
	public ObscuredInt Rank; //Field offset: 0x10
	[JsonProperty("UnitsPoolCount")]
	public ObscuredInt UnitsPoolCount; //Field offset: 0x24
	[JsonProperty("HeroesPoolCount")]
	public ObscuredInt HeroesPoolCount; //Field offset: 0x38
	[JsonProperty("CurrentDailyRewardDay")]
	public ObscuredInt CurrentDailyRewardDay; //Field offset: 0x4C
	[JsonProperty("PurchasesCount")]
	public ObscuredInt purchasesCount; //Field offset: 0x60
	[JsonProperty("GemMineLevel")]
	public ObscuredInt gemMineLevel; //Field offset: 0x74
	[JsonProperty("TimeShift")]
	public ObscuredLong TimeShift; //Field offset: 0x88
	[JsonProperty("CTS")]
	public ObscuredLong CheatTimeShift; //Field offset: 0xB0
	[JsonProperty("ServerCheatTimeShift")]
	public ObscuredLong ServerCheatTimeShift; //Field offset: 0xD8
	[JsonProperty("Resources")]
	public Dictionary<ResourceType, ObscuredInt> Resources; //Field offset: 0x100
	[JsonProperty("Statistics")]
	public Dictionary<String, ObscuredInt> Statistics; //Field offset: 0x108
	[JsonProperty("PricesShiftIndex")]
	public Dictionary<String, ObscuredInt> PricesShiftIndex; //Field offset: 0x110
	[JsonProperty("TownHall")]
	public Dictionary<FractionType, ObscuredInt> TownHall; //Field offset: 0x118
	[JsonProperty("ActivityRewards")]
	public List<DataModelActivityReward> ActivityRewards; //Field offset: 0x120
	[JsonProperty("Timers")]
	public DataModelTimersBefore Timers; //Field offset: 0x128
	[JsonProperty("Market")]
	public DataModelMarketBefore Market; //Field offset: 0x130
	[JsonProperty("FragmentSummon")]
	public DataModelFragmentSummonBefore fragmentSummon; //Field offset: 0x138
	[JsonProperty("Fuse")]
	public DataModelFuseBefore Fuse; //Field offset: 0x140
	[JsonProperty("Mail")]
	public List<DataModelLetter> letters; //Field offset: 0x148
	[JsonProperty("TowerEvent")]
	public DataModelTowerBefore TowerEvent; //Field offset: 0x150
	[JsonProperty("ShopPacks")]
	public List<DataModelShopPack> ShopPacks; //Field offset: 0x158
	[JsonProperty("slots")]
	public List<DataModelSparringPitSlot> slots; //Field offset: 0x160
	[JsonProperty("CompletedBattlePuzzles")]
	public ObscuredInt CompletedBattlePuzzles; //Field offset: 0x168
	[JsonProperty("ActiveDays")]
	public Dictionary<Int32, ObscuredLong> ActiveDays; //Field offset: 0x180
	[JsonProperty("Compensations")]
	public List<String> Compensations; //Field offset: 0x188
	[JsonProperty("CardLevelCapLevel")]
	public ObscuredInt CardLevelCapLevel; //Field offset: 0x190
	[JsonProperty("UnlockFeatures")]
	public Dictionary<UnlockFeature, ObscuredBool> UnlockFeatures; //Field offset: 0x1A8
	[JsonProperty("CardUniqCounter")]
	public ObscuredULong CardUniqCounter; //Field offset: 0x1B0
	[JsonProperty("EquipmentUniqCounter")]
	public ObscuredULong EquipmentUniqCounter; //Field offset: 0x1D8
	[JsonProperty("LetterUniqCounter")]
	public ObscuredULong LetterUniqCounter; //Field offset: 0x200

	[JsonIgnore]
	[ProtoMember(23, Name = "ActiveDays")]
	public IDictionary<Int32, Int64> ActiveDaysProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(13, Name = "ActivityRewards")]
	public List<DataModelActivityReward> ActivityRewardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	[JsonIgnore]
	[ProtoMember(26, Name = "CardLevelCapLevel")]
	public int CardLevelCapLevelProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(28, Name = "CardUniqCounter")]
	public ulong CardUniqCounterProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "CheatTimeShift")]
	public long CheatTimeShiftProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(24, Name = "Compensations")]
	public List<String> CompensationsProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	[JsonIgnore]
	[ProtoMember(22, Name = "CompletedBattlePuzzles")]
	public int CompletedBattlePuzzlesProto
	{
		 get { } //Length: 52
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "CurrentDailyRewardDay")]
	public int CurrentDailyRewardDayProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(29, Name = "EquipmentUniqCounter")]
	public ulong EquipmentUniqCounterProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(16, Name = "fragmentSummon")]
	public DataModelFragmentSummonBefore fragmentSummonProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	[JsonIgnore]
	[ProtoMember(17, Name = "Fuse")]
	public DataModelFuseBefore FuseProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "gemMineLevel")]
	public int gemMineLevelProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "HeroesPoolCount")]
	public int HeroesPoolCountProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(18, Name = "letters")]
	public List<DataModelLetter> lettersProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	[JsonIgnore]
	[ProtoMember(30, Name = "LetterUniqCounter")]
	public ulong LetterUniqCounterProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(15, Name = "Market")]
	public DataModelMarketBefore MarketProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	[JsonIgnore]
	[ProtoMember(11, Name = "PricesShiftIndex")]
	public IDictionary<String, Int32> PricesShiftIndexProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "purchasesCount")]
	public int purchasesCountProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Rank")]
	public int RankProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "Resources")]
	public IDictionary<Int32, Int32> ResourcesProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(25, Name = "ServerCheatTimeShift")]
	public long ServerCheatTimeShiftProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(20, Name = "ShopPacks")]
	public List<DataModelShopPack> ShopPacksProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	[JsonIgnore]
	[ProtoMember(21, Name = "slots")]
	public List<DataModelSparringPitSlot> slotsProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	[JsonIgnore]
	[ProtoMember(10, Name = "Statistics")]
	public IDictionary<String, Int32> StatisticsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(14, Name = "Timers")]
	public DataModelTimersBefore TimersProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "TimeShift")]
	public long TimeShiftProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(19, Name = "TowerEvent")]
	public DataModelTowerBefore TowerEventProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	[JsonIgnore]
	[ProtoMember(12, Name = "TownHall")]
	public IDictionary<Int32, Int32> TownHallProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "UnitsPoolCount")]
	public int UnitsPoolCountProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(27, Name = "UnlockFeatures")]
	public IDictionary<Int32, Boolean> UnlockFeaturesProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	public DataRootModelMainBefore() { }

	public IDictionary<Int32, Int64> get_ActiveDaysProto() { }

	public List<DataModelActivityReward> get_ActivityRewardsProto() { }

	public int get_CardLevelCapLevelProto() { }

	public ulong get_CardUniqCounterProto() { }

	public long get_CheatTimeShiftProto() { }

	public List<String> get_CompensationsProto() { }

	public int get_CompletedBattlePuzzlesProto() { }

	public int get_CurrentDailyRewardDayProto() { }

	public ulong get_EquipmentUniqCounterProto() { }

	public DataModelFragmentSummonBefore get_fragmentSummonProto() { }

	public DataModelFuseBefore get_FuseProto() { }

	public int get_gemMineLevelProto() { }

	public int get_HeroesPoolCountProto() { }

	public List<DataModelLetter> get_lettersProto() { }

	public ulong get_LetterUniqCounterProto() { }

	public DataModelMarketBefore get_MarketProto() { }

	public IDictionary<String, Int32> get_PricesShiftIndexProto() { }

	public int get_purchasesCountProto() { }

	public int get_RankProto() { }

	public IDictionary<Int32, Int32> get_ResourcesProto() { }

	public long get_ServerCheatTimeShiftProto() { }

	public List<DataModelShopPack> get_ShopPacksProto() { }

	public List<DataModelSparringPitSlot> get_slotsProto() { }

	public IDictionary<String, Int32> get_StatisticsProto() { }

	public DataModelTimersBefore get_TimersProto() { }

	public long get_TimeShiftProto() { }

	public DataModelTowerBefore get_TowerEventProto() { }

	public IDictionary<Int32, Int32> get_TownHallProto() { }

	public int get_UnitsPoolCountProto() { }

	public IDictionary<Int32, Boolean> get_UnlockFeaturesProto() { }

	public void set_ActiveDaysProto(IDictionary<Int32, Int64> value) { }

	public void set_ActivityRewardsProto(List<DataModelActivityReward> value) { }

	public void set_CardLevelCapLevelProto(int value) { }

	public void set_CardUniqCounterProto(ulong value) { }

	public void set_CheatTimeShiftProto(long value) { }

	public void set_CompensationsProto(List<String> value) { }

	public void set_CompletedBattlePuzzlesProto(int value) { }

	public void set_CurrentDailyRewardDayProto(int value) { }

	public void set_EquipmentUniqCounterProto(ulong value) { }

	public void set_fragmentSummonProto(DataModelFragmentSummonBefore value) { }

	public void set_FuseProto(DataModelFuseBefore value) { }

	public void set_gemMineLevelProto(int value) { }

	public void set_HeroesPoolCountProto(int value) { }

	public void set_lettersProto(List<DataModelLetter> value) { }

	public void set_LetterUniqCounterProto(ulong value) { }

	public void set_MarketProto(DataModelMarketBefore value) { }

	public void set_PricesShiftIndexProto(IDictionary<String, Int32> value) { }

	public void set_purchasesCountProto(int value) { }

	public void set_RankProto(int value) { }

	public void set_ResourcesProto(IDictionary<Int32, Int32> value) { }

	public void set_ServerCheatTimeShiftProto(long value) { }

	public void set_ShopPacksProto(List<DataModelShopPack> value) { }

	public void set_slotsProto(List<DataModelSparringPitSlot> value) { }

	public void set_StatisticsProto(IDictionary<String, Int32> value) { }

	public void set_TimersProto(DataModelTimersBefore value) { }

	public void set_TimeShiftProto(long value) { }

	public void set_TowerEventProto(DataModelTowerBefore value) { }

	public void set_TownHallProto(IDictionary<Int32, Int32> value) { }

	public void set_UnitsPoolCountProto(int value) { }

	public void set_UnlockFeaturesProto(IDictionary<Int32, Boolean> value) { }

}

