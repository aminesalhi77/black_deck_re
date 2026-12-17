namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureTransitionTooltips : FeatureBase, IFeatureTransitionTooltips, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IBaseWindow> <>9__23_0; //Field offset: 0x8
		[Nullable(0)]
		public static Action <>9__27_1; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDataModelItem, Boolean> <>9__51_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDataModelItem, Boolean> <>9__53_0; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IBaseWindow, Boolean> <>9__56_1; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__62_0; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__62_1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__62_2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IBaseWindow, Boolean> <>9__65_2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IBaseWindow, Boolean> <>9__66_1; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<RectTransform> <>9__66_0; //Field offset: 0x58

		private static <>c() { }

		public <>c() { }

		internal bool <AddGuildBoss>b__56_1(IBaseWindow w) { }

		internal void <AddGuildChat>b__66_0(RectTransform _) { }

		internal bool <AddGuildChat>b__66_1(IBaseWindow w) { }

		internal bool <AddGuildsItem>b__65_2(IBaseWindow w) { }

		internal void <AddMissions>b__27_1() { }

		internal bool <CheckAnyCard>b__53_0(IDataModelItem l) { }

		internal bool <CheckEquipment>b__51_0(IDataModelItem l) { }

		internal IBaseWindow <GetUniversalShopInfo>b__23_0() { }

		[NullableContext(2)]
		internal IBaseWindow <Go>b__62_0() { }

		[NullableContext(2)]
		internal IBaseWindow <Go>b__62_1() { }

		[NullableContext(2)]
		internal IBaseWindow <Go>b__62_2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__72
	{
		[Nullable(0)]
		public static readonly <>c__72<T> <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IBaseWindow, Boolean> <>9__72_1; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IBaseWindow, Boolean> <>9__72_5; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IBaseWindow, Boolean> <>9__72_3; //Field offset: 0x0

		private static <>c__72`1() { }

		public <>c__72`1() { }

		internal bool <OpenGuildFeatureWindow>b__72_1(IBaseWindow w) { }

		internal bool <OpenGuildFeatureWindow>b__72_3(IBaseWindow w) { }

		internal bool <OpenGuildFeatureWindow>b__72_5(IBaseWindow w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		[Nullable(0)]
		public string equipmentSet; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		[NullableContext(0)]
		internal bool <SetTransitionTooltipsWindows>b__0(IConfigSetEquipment s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		[Nullable(0)]
		public FeatureTransitionTooltips <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public TransitionTooltipsWindow window; //Field offset: 0x18
		[Nullable(0)]
		public IConfigCardSkin configCardSkin; //Field offset: 0x20
		[Nullable(0)]
		public IConfigLiveOpsEvent liveOpsShopEvent; //Field offset: 0x28

		public <>c__DisplayClass18_0() { }

		internal void <SetupCardSkin>b__0() { }

		internal void <SetupCardSkin>b__1() { }

		internal void <SetupCardSkin>b__2() { }

		internal void <SetupCardSkin>b__3() { }

		internal void <SetupCardSkin>b__4() { }

		internal void <SetupCardSkin>b__5() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		[Nullable(0)]
		public FeatureTransitionTooltips <>4__this; //Field offset: 0x10
		public ShopTabs tabs; //Field offset: 0x18
		[Nullable(0)]
		public string packId; //Field offset: 0x20
		[Nullable(0)]
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass20_0() { }

		internal void <AddShop>b__0(RectTransform _) { }

		internal void <AddShop>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public FeatureTransitionTooltips <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IConfigLiveOpsEvent eventConfig; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal void <AddUniversalLiveOpsEventsShop>b__0(RectTransform _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public UniversalShopInfo shopInfo; //Field offset: 0x10
		[Nullable(0)]
		public FeatureTransitionTooltips <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string shopId; //Field offset: 0x20
		[Nullable(0)]
		public Func<DateTime> getRefreshTime; //Field offset: 0x28

		public <>c__DisplayClass22_0() { }

		internal void <AddUniversalShop>b__0(RectTransform _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		[Nullable(0)]
		public FeatureTransitionTooltips <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public TransitionTooltipsWindow window; //Field offset: 0x18

		public <>c__DisplayClass24_0() { }

		internal void <AddBattlePass>b__0(RectTransform _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		[Nullable(0)]
		public FeatureTransitionTooltips <>4__this; //Field offset: 0x10
		public int tabIndex; //Field offset: 0x18
		[Nullable(0)]
		public Action <>9__1; //Field offset: 0x20

		public <>c__DisplayClass26_0() { }

		internal void <AddQuests>b__0(RectTransform _) { }

		internal void <AddQuests>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		[Nullable(0)]
		public FeatureTransitionTooltips <>4__this; //Field offset: 0x10
		public int tabIndex; //Field offset: 0x18
		[Nullable(0)]
		public Action <>9__1; //Field offset: 0x20

		public <>c__DisplayClass28_0() { }

		internal void <AddChallenges>b__0(RectTransform _) { }

		internal void <AddChallenges>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		[Nullable(0)]
		public string param; //Field offset: 0x10
		[Nullable(0)]
		public FeatureTransitionTooltips <>4__this; //Field offset: 0x18

		public <>c__DisplayClass36_0() { }

		internal void <AddCampaign>b__0(RectTransform _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		[Nullable(0)]
		public string param; //Field offset: 0x10
		[Nullable(0)]
		public FeatureTransitionTooltips <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public Action<IBaseWindow> <>9__1; //Field offset: 0x20

		public <>c__DisplayClass37_0() { }

		internal void <AddArena>b__0(RectTransform _) { }

		[NullableContext(0)]
		internal void <AddArena>b__1(IBaseWindow arenaWindow) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		[Nullable(0)]
		public FeatureTransitionTooltips <>4__this; //Field offset: 0x10
		public int index; //Field offset: 0x18

		public <>c__DisplayClass40_0() { }

		internal void <AddDungeon>b__0(RectTransform _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_0
	{
		[Nullable(0)]
		public IConfigAdRewardsBattleRewardLoot reward; //Field offset: 0x10
		[Nullable(0)]
		public FeatureTransitionTooltips <>4__this; //Field offset: 0x18

		public <>c__DisplayClass43_0() { }

		internal void <AddAds>b__0(RectTransform rect) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		public ResourceType resourceType; //Field offset: 0x10

		public <>c__DisplayClass50_0() { }

		internal bool <CheckResourceType>b__0(IDataModelItem l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass52_0
	{
		[Nullable(0)]
		public IConfigCard card; //Field offset: 0x10

		public <>c__DisplayClass52_0() { }

		internal bool <CheckCard>b__0(IDataModelItem item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_0
	{
		[Nullable(0)]
		public IConfigCardSkin configCardSkin; //Field offset: 0x10

		public <>c__DisplayClass54_0() { }

		internal bool <CheckConfigCardSkin>b__0(IDataModelItem l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass63_0
	{
		[Nullable(0)]
		public IBaseWindow baseWindow; //Field offset: 0x10

		public <>c__DisplayClass63_0() { }

		internal bool <HideAllOtherWindows>b__0(IBaseWindow window) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass64_0
	{
		[Nullable(0)]
		public Action callback; //Field offset: 0x10

		public <>c__DisplayClass64_0() { }

		internal void <HideWithBattleWindow>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass71_0
	{
		public Nullable<ResourceType> resource; //Field offset: 0x10
		[Nullable(0)]
		public FeatureTransitionTooltips <>4__this; //Field offset: 0x18
		public bool isEquipment; //Field offset: 0x20
		[Nullable(0)]
		public IConfigCard configCard; //Field offset: 0x28
		public bool isAnyCard; //Field offset: 0x30
		[Nullable(0)]
		public IConfigCardSkin configCardSkin; //Field offset: 0x38

		public <>c__DisplayClass71_0() { }

		[NullableContext(0)]
		internal IReadOnlyList<IDataModelItem> <IsMatchingGuildShopItem>b__1(IConfigGuildShopSlot slot) { }

		internal bool <IsMatchingGuildShopItem>g__MatchesCriteria|0(IReadOnlyList<IDataModelItem> lootItems) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass72_0
	{
		[Nullable(0)]
		public string poolTag; //Field offset: 0x0
		[Nullable(0)]
		public WindowData data; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<IBaseWindow, Boolean> condition; //Field offset: 0x0

		public <>c__DisplayClass72_0`1() { }

		internal bool <OpenGuildFeatureWindow>b__4(IBaseWindow w) { }

		internal void <OpenGuildFeatureWindow>g__Action|0() { }

		internal void <OpenGuildFeatureWindow>g__Action|2() { }

	}

	[CompilerGenerated]
	private struct <SendStatistics>d__61 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public string key; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x10
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x18
	private IFeatureGuilds _featureGuilds; //Field offset: 0x20
	private IFeaturePlayer _featurePlayer; //Field offset: 0x28
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x30
	private IFeatureArena _featureArena; //Field offset: 0x38
	private IFeatureBattlePass _featureBattlePass; //Field offset: 0x40
	private IFeatureBattle _featureBattle; //Field offset: 0x48
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x50
	private IFeatureOffers _featureOffers; //Field offset: 0x58
	private IFeatureShopPacks _featureShopPacks; //Field offset: 0x60
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x68
	private IFeatureDungeons _featureDungeons; //Field offset: 0x70
	private IFeatureSummon _featureSummon; //Field offset: 0x78
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x80
	private readonly Dictionary<String, UniversalShopInfo> _universalShopMap; //Field offset: 0x88

	public FeatureTransitionTooltips() { }

	[CompilerGenerated]
	private void <AddDeckBuilder>b__25_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddDungeons>b__39_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddFactionDungeons>b__59_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddForge>b__42_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddGodsDeckBuilder>b__44_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddGuildBoss>b__56_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddGuildQuests>b__55_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddGuildShop>b__45_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddGuildsItem>b__65_0(RectTransform _) { }

	[CompilerGenerated]
	internal static void <AddGuildsItem>g__Action|65_1() { }

	[CompilerGenerated]
	private void <AddGuildWars>b__57_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddLiveOps>b__58_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddMarket>b__41_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddMissions>b__27_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddPlayerInfo>b__48_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddSettings>b__47_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddSummon>b__29_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddSummonElite>b__31_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddSummonFragment>b__34_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddSummonGods>b__35_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddSummonHero>b__32_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddSummonPremium>b__33_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddSummonRegular>b__30_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddTower>b__38_0(RectTransform _) { }

	[CompilerGenerated]
	private void <AddTownHall>b__46_0(RectTransform _) { }

	private void AddAds(TransitionTooltipsWindow window) { }

	private void AddArena(TransitionTooltipsWindow window, string param = null) { }

	private void AddBattlePass(TransitionTooltipsWindow window) { }

	private void AddCampaign(TransitionTooltipsWindow window, string param = null) { }

	private void AddChallenges(TransitionTooltipsWindow window, int tabIndex = 0) { }

	private void AddDeckBuilder(TransitionTooltipsWindow window) { }

	private void AddDungeon(TransitionTooltipsWindow window, string id) { }

	private void AddDungeons(TransitionTooltipsWindow window) { }

	private void AddFactionDungeons(TransitionTooltipsWindow window) { }

	private void AddForge(TransitionTooltipsWindow window) { }

	private void AddGodsDeckBuilder(TransitionTooltipsWindow window) { }

	private void AddGuildBoss(TransitionTooltipsWindow window) { }

	private void AddGuildChat(TransitionTooltipsWindow window) { }

	private void AddGuildQuests(TransitionTooltipsWindow window) { }

	[NullableContext(2)]
	private void AddGuildShop(TransitionTooltipsWindow window, Nullable<ResourceType> resource = null, bool isEquipment = false, IConfigCard configCard = null, bool isAnyCard = false, IConfigCardSkin configCardSkin = null) { }

	private void AddGuildsItem(TransitionTooltipsWindow window) { }

	private void AddGuildWars(TransitionTooltipsWindow window) { }

	private void AddLiveOps(TransitionTooltipsWindow window) { }

	private void AddMarket(TransitionTooltipsWindow window) { }

	private void AddMissions(TransitionTooltipsWindow window) { }

	private void AddPlayerInfo(TransitionTooltipsWindow window) { }

	private void AddQuests(TransitionTooltipsWindow window, int tabIndex = 0) { }

	private void AddSettings(TransitionTooltipsWindow window) { }

	private void AddShop(TransitionTooltipsWindow window, ShopTabs tabs = 1, string packId = "") { }

	private void AddSummon(TransitionTooltipsWindow window) { }

	private void AddSummonElite(TransitionTooltipsWindow window) { }

	private void AddSummonFragment(TransitionTooltipsWindow window) { }

	private void AddSummonGods(TransitionTooltipsWindow window) { }

	private void AddSummonHero(TransitionTooltipsWindow window) { }

	private void AddSummonPremium(TransitionTooltipsWindow window) { }

	private void AddSummonRegular(TransitionTooltipsWindow window) { }

	private void AddTower(TransitionTooltipsWindow window, bool isShowLocked = false) { }

	private void AddTownHall(TransitionTooltipsWindow window) { }

	private void AddUniversalLiveOpsEventsShop(TransitionTooltipsWindow window, IConfigLiveOpsEvent eventConfig) { }

	private void AddUniversalShop(TransitionTooltipsWindow window, string shopId, Func<DateTime> getRefreshTime) { }

	private bool CheckAnyCard(IReadOnlyList<IDataModelItem> loot) { }

	private bool CheckCard(IReadOnlyList<IDataModelItem> loot, IConfigCard card) { }

	private bool CheckConfigCardSkin(IReadOnlyList<IDataModelItem> loot, IConfigCardSkin configCardSkin) { }

	private bool CheckEquipment(IReadOnlyList<IDataModelItem> loot) { }

	private bool CheckItem(IReadOnlyList<IDataModelItem> loot, Func<IDataModelItem, Boolean> condition) { }

	private bool CheckResourceType(IReadOnlyList<IDataModelItem> loot, ResourceType resourceType) { }

	public override void CheckStatistics(Nullable<ResourceType> resourceType) { }

	private UniversalShopInfo GetUniversalShopInfo(string shopId) { }

	public override void Go(string target, string param = null) { }

	private void HideAllOtherWindows(IBaseWindow baseWindow) { }

	private void HideWithBattleWindow(Action callback) { }

	private bool IsGuildsShopLocked() { }

	private bool IsLiveOpsLocked() { }

	[NullableContext(2)]
	private bool IsMatchingGuildShopItem(Nullable<ResourceType> resource = null, bool isEquipment = false, IConfigCard configCard = null, bool isAnyCard = false, IConfigCardSkin configCardSkin = null) { }

	private bool IsUniversalArenaShopLocked() { }

	private bool IsUniversalFactionDungeonShopLocked() { }

	public virtual void OnInitialized() { }

	public override void OpenGuildFeatureWindow(string poolTag, WindowData data = null, Func<IBaseWindow, Boolean> condition = null) { }

	[AsyncStateMachine(typeof(<SendStatistics>d__61))]
	private UniTask SendStatistics(string key, CancellationToken token) { }

	public override void SetTransitionTooltipsWindows(ITransitionTooltipsWindow iwindow, Nullable<ResourceType> resourceType, Nullable<MissionTrigger> missionTrigger, string equipmentSet, string places, IConfigCard card, string shopCategory, string convertCategory, string softCurrency, IConfigCardSkin configCardSkin) { }

	private void SetupCardSkin(TransitionTooltipsWindow window, IConfigCardSkin configCardSkin) { }

	private bool ShouldShowUniversalShopForSkin(string shopId, IConfigCardSkin skin) { }

}

