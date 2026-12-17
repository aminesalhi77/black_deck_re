namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class CreateManager : ICreateManager, ICreateEquipmentManager, ICreateResolverManager, ICreateLootManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelItem, IDataModelItem> <>9__7_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelItem, DataModelItem> <>9__18_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IBattleDataDeadResult, BattleDataDeadResult> <>9__23_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IBattleDataCardEffect, BattleDataCardEffect> <>9__24_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal BattleDataCardEffect <GetBattleDataCardEffect>b__24_0(IBattleDataCardEffect cardEffect) { }

		[NullableContext(0)]
		internal BattleDataDeadResult <GetBattleDataDeadResults>b__23_0(IBattleDataDeadResult deadResult) { }

		[NullableContext(0)]
		internal IDataModelItem <GetMergeRewards>b__7_0(IDataModelItem i) { }

		[NullableContext(0)]
		internal DataModelItem <RemoveAllItems>b__18_0(IDataModelItem x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		[Nullable(0)]
		public DataFeatureCardCollection featureCardCollection; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		[NullableContext(0)]
		internal IDeckCard <GetCardsFromFuseId>b__0(KeyValuePair<Int32, ObscuredString> slot) { }

	}

	private IDataContext _context; //Field offset: 0x10

	public override IReadOnlyList<JsonConverter> GetConverters
	{
		 get { } //Length: 4620
	}

	public CreateManager(IDataRequestContext context) { }

	public override IReadOnlyList<IDataModelCard> DataCardsLoad(NetworkPlayerDeck deck) { }

	public override List<IDataModelItem> GenerateLoot(IEnumerable<IDataLootConfig> lootEntries, int rank, IGameRandom random, int limit = -1, bool withChanceLoot = true) { }

	public override IReadOnlyList<JsonConverter> get_GetConverters() { }

	public override List<IDataModelItem> GetAllPossibleLoot(IReadOnlyList<IDataLootConfig> lootConfigs, bool limitedLoot, int limit, Dictionary<IDataLootConfig, Int32> limitOverrides = null) { }

	public override List<IDataModelItem> GetAllPossibleLootWithType(IReadOnlyList<IDataLootConfig> lootConfigs, GameItemType itemType, bool limitedLoot, int limit) { }

	public override IReadOnlyList<IBattleDataCardEffect> GetBattleDataCardEffect(IReadOnlyList<IBattleDataCardEffect> cardEffects) { }

	public override IReadOnlyList<IBattleDataDeadResult> GetBattleDataDeadResults(IReadOnlyList<IBattleDataDeadResult> deadResults) { }

	public override List<IDeckCard> GetCardsFromFuseId(string fuseId) { }

	public override IDataModelEquipment GetEquipmentToLevel(IDataModelEquipment equipment, int toLevel) { }

	public override IEventTime GetEventTime(DateTime startTime, DateTime endTime) { }

	private List<IDataModelItem> GetItemsFromItemGroup(IDataLootConfig config, bool limitedLoot, int limit, Dictionary<IDataLootConfig, Int32> limitOverrides) { }

	private List<IDataModelItem> GetItemsFromItemGroup(IGameItemGroup group, int configLimit, bool limitedLoot, int limit, Dictionary<IDataLootConfig, Int32> limitOverrides) { }

	public override IReadOnlyList<IDataModelItem> GetLeagueReward(Leagues league, IGameRandom random) { }

	public override IDataModelProgressCampaign GetLevelProgress() { }

	public override IReadOnlyList<IDataModelItem> GetMergeRewards(IReadOnlyList<IDataOfferActive> groupOffers) { }

	private HashSet<T> GetPossibleEquipmentGenerationParameters(string key, WeightItemType weightType) { }

	private static HashSet<T> GetPossibleEquipmentGenerationParameters(IConfigItemGenerationWeight parameter) { }

	public override ITowerCheckpointProgress GetTowerProgress(int startFloor) { }

	private int LootSortFunc(IDataModelItem a, IDataModelItem b) { }

	public override IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards) { }

	public override IReadOnlyList<IDataModelItem> MineRewards(int gemMineCount) { }

	public override void RemoveAllItems(ref IReadOnlyList<IDataModelItem>& items, GameItemType type) { }

	private static void RemoveAllItems(ref List<DataModelItem>& items, GameItemType type) { }

	public override IReadOnlyList<IDataModelItem> SortRewards(IReadOnlyList<IDataModelItem> rawRewards) { }

}

