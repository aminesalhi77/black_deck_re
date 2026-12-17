namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeaturePossibleLoot : FeatureBase, IFeaturePossibleLoot, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IReadOnlyList`1<IDataModelItem>, IEnumerable`1<IDataModelItem>> <>9__23_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IReadOnlyList`1<IDataModelItem>, IEnumerable`1<IDataModelItem>> <>9__23_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal IEnumerable<IDataModelItem> <CombineLoot>b__23_0(IReadOnlyList<IDataModelItem> loot) { }

		[NullableContext(0)]
		internal IEnumerable<IDataModelItem> <CombineLoot>b__23_2(IReadOnlyList<IDataModelItem> loot) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public ResourceType resourceFilter; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		[NullableContext(0)]
		internal bool <GetDungeonsPossibleLoot>b__0(IDataModelItem x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		[NullableContext(0)]
		internal bool <GetDungeonConfig>b__0(IDungeonConfig dungeon) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public IDataModelItem item; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		[NullableContext(0)]
		internal bool <GetOneItemByRank>b__0(IDataModelEquipment x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public IDataModelItem item; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		[NullableContext(0)]
		internal bool <CombineLoot>b__1(IDataModelItem targetItem) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_1
	{
		[Nullable(0)]
		public IDataModelItem item; //Field offset: 0x10

		public <>c__DisplayClass23_1() { }

		[NullableContext(0)]
		internal bool <CombineLoot>b__3(IDataModelItem targetItem) { }

		[NullableContext(0)]
		internal bool <CombineLoot>b__4(IDataModelItem targetItem) { }

	}

	[CompilerGenerated]
	private struct <InitializeLoot>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeaturePossibleLoot <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IConfigCampaignChapter> <chapters>5__2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IDungeonConfig> <dungeons>5__3; //Field offset: 0x30
		private int <chapterIndex>5__4; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IFeatureDecks _featureDecks; //Field offset: 0x10
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x18
	private IFeatureRewards _featureRewards; //Field offset: 0x20
	private DataFeaturePossibleLoot _dataFeaturePossibleLoot; //Field offset: 0x28

	private Dictionary<String, List`1<IDataModelItem>> _cachedLoot
	{
		private get { } //Length: 28
	}

	public FeaturePossibleLoot() { }

	private List<IDataModelItem> ClearLootFromEmptyPackages(IEnumerable<IDataModelItem> items) { }

	public override void CombineLoot(IReadOnlyList<IDataModelItem> loot, out List<IDataModelItem>& ring, out List<IDataModelItem>& necklace, out List<IDataModelItem>& banner, out List<IDataModelItem>& others) { }

	public override void CombineLoot(List<IReadOnlyList`1<IDataModelItem>> loots, out IReadOnlyList<IDataModelItem>& equipments, out int equipmentMinRank, out int equipmentMaxRank, out IReadOnlyList<IDataModelItem>& resources) { }

	private Dictionary<String, List`1<IDataModelItem>> get__cachedLoot() { }

	private IReadOnlyList<IDataModelItem> GetAllItems(IEnumerable<IDataModelItem> items, GameItemType type) { }

	private IReadOnlyList<IDataLootConfig> GetCampaignLevelLootConfig(int levelAbsoluteNumber, int campaignDifficulty) { }

	public override IReadOnlyList<IDataModelItem> GetCampaignPossibleLimitedLoot(int currentEpisode, int currentLevel, int campaignDifficulty, int lootReceivedCount) { }

	public override IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int levelAbsoluteNumber, int campaignDifficulty, GameItemType itemType) { }

	public override void GetCampaignPossibleLoot(out List<IReadOnlyList`1<IDataModelItem>>& loots, int currentEpisode, int campaignDifficulty) { }

	public override IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int currentEpisode, int currentLevel, int campaignDifficulty) { }

	public override IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int levelAbsoluteNumber, int campaignDifficulty) { }

	public override IReadOnlyList<IDataModelItem> GetCampaignPossibleUnlimitedLoot(int currentEpisode, int currentLevel, int campaignDifficulty) { }

	private IDungeonConfig GetDungeonConfig(string id) { }

	public override IReadOnlyList<IDataModelItem> GetDungeonsPossibleLimitedLoot(string dungeonId, int level, int limit) { }

	public override IReadOnlyList<IDataModelItem> GetDungeonsPossibleLoot(string dungeonId, int level, ResourceType resourceFilter) { }

	public override IReadOnlyList<IDataModelItem> GetDungeonsPossibleLoot(string dungeonId, int level) { }

	public override IReadOnlyList<IDataModelItem> GetDungeonsPossibleUnlimitedLoot(string dungeonId, int level) { }

	public override void GetItemMinMaxRank(IReadOnlyList<IDataModelItem> items, out int equipmentMinRank, out int equipmentMaxRank) { }

	public override List<IDataModelEquipment> GetOneItemByRank(IReadOnlyList<IDataModelItem> items) { }

	public override IReadOnlyList<IDataModelItem> GetPackagePossibleLoot(ILootPackage lootPackage) { }

	[AsyncStateMachine(typeof(<InitializeLoot>d__7))]
	public override UniTask InitializeLoot(CancellationToken token) { }

	public virtual void OnInitialized() { }

}

