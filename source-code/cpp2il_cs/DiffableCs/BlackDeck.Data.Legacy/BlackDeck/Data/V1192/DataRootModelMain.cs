namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataRootModelMain
{
	[JsonProperty("Rank")]
	public int Rank; //Field offset: 0x10
	[JsonProperty("UnitsPoolCount")]
	public int UnitsPoolCount; //Field offset: 0x14
	[JsonProperty("HeroesPoolCount")]
	public int HeroesPoolCount; //Field offset: 0x18
	[JsonProperty("CurrentDailyRewardDay")]
	public int CurrentDailyRewardDay; //Field offset: 0x1C
	[JsonProperty("PurchasesCount")]
	public int purchasesCount; //Field offset: 0x20
	[JsonProperty("GemMineLevel")]
	public int gemMineLevel; //Field offset: 0x24
	[JsonProperty("TimeShift")]
	public long TimeShift; //Field offset: 0x28
	[JsonProperty("CTS")]
	public long CheatTimeShift; //Field offset: 0x30
	[JsonProperty("Resources")]
	public Dictionary<ResourceType, Int32> Resources; //Field offset: 0x38
	[JsonProperty("Statistics")]
	public Dictionary<String, Int32> Statistics; //Field offset: 0x40
	[JsonProperty("PricesShiftIndex")]
	public Dictionary<String, Int32> PricesShiftIndex; //Field offset: 0x48
	[JsonProperty("TownHall")]
	public Dictionary<FractionType, Int32> TownHall; //Field offset: 0x50
	[JsonProperty("ActivityRewards")]
	public List<DataModelActivityReward> ActivityRewards; //Field offset: 0x58
	[JsonProperty("Timers")]
	public DataModelTimers Timers; //Field offset: 0x60
	[JsonProperty("Market")]
	public DataModelMarket Market; //Field offset: 0x68
	[JsonProperty("FragmentSummon")]
	public DataModelFragmentSummon fragmentSummon; //Field offset: 0x70
	[JsonProperty("Fuse")]
	public DataModelFuse Fuse; //Field offset: 0x78
	[JsonProperty("Mail")]
	public List<DataModelLetter> letters; //Field offset: 0x80
	[JsonProperty("TowerEvent")]
	public DataModelTower TowerEvent; //Field offset: 0x88
	[JsonProperty("ShopPacks")]
	public List<DataModelShopPack> ShopPacks; //Field offset: 0x90
	[JsonProperty("slots")]
	public List<DataModelSparringPitSlot> slots; //Field offset: 0x98
	[JsonProperty("CompletedBattlePuzzles")]
	public int CompletedBattlePuzzles; //Field offset: 0xA0

	public DataRootModelMain() { }

}

