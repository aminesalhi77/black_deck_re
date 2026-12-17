namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureAutoGrinding : FeatureBase, IFeatureAutoGrinding, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<SellEquipmentsRequest> <>9__66_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__68_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDeckCard, Int32> <>9__88_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__88_1; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__89_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal void <AutoSellEquipment>b__66_0(SellEquipmentsRequest r) { }

		[NullableContext(0)]
		internal int <CampaignInstantBattles>b__88_0(IDeckCard x) { }

		[NullableContext(0)]
		internal bool <CampaignInstantBattles>b__88_1(IDeckCard x) { }

		[NullableContext(0)]
		internal bool <DungeonsInstantBattles>b__89_0(IDeckCard x) { }

		[NullableContext(0)]
		internal bool <TryContinueGrinding>b__68_0(IDeckCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass62_0
	{
		public bool full; //Field offset: 0x10
		[Nullable(0)]
		public FeatureAutoGrinding <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string place; //Field offset: 0x20

		public <>c__DisplayClass62_0() { }

		internal bool <StartBattle>b__1() { }

		internal bool <StartBattle>b__2() { }

		internal IBaseWindow <StartBattle>g__OnShow|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass74_0
	{
		public bool wait; //Field offset: 0x10

		public <>c__DisplayClass74_0() { }

		internal void <TryAutoRefillStamina>b__0() { }

		internal bool <TryAutoRefillStamina>b__1() { }

	}

	[CompilerGenerated]
	private struct <CampaignInstantBattles>d__88 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAutoGrinding <>4__this; //Field offset: 0x18
		public int count; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private CampaignFinishBattleRequest <campaignFinishBattleRequest>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<CampaignFinishBattleRequest> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DungeonsInstantBattles>d__89 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAutoGrinding <>4__this; //Field offset: 0x18
		public int count; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private DungeonsFinishBattleRequest <dungeonsFinishBattleRequest>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DungeonsFinishBattleRequest> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InstantBattles>d__86 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAutoGrinding <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartBattle>d__62 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public bool full; //Field offset: 0x18
		[Nullable(0)]
		public FeatureAutoGrinding <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string place; //Field offset: 0x28
		public bool isUI; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		private <>c__DisplayClass62_0 <>8__1; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartGrinding>d__61 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAutoGrinding <>4__this; //Field offset: 0x18
		public bool full; //Field offset: 0x20
		public bool isUI; //Field offset: 0x21
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		public string place; //Field offset: 0x30
		[Nullable(0)]
		private AutoGrindingBattleRequest <request>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<AutoGrindingBattleRequest> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryAutoRefillStamina>d__74 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAutoGrinding <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IFeaturePreBattleWindows featurePreBattleWindows; //Field offset: 0x20
		public int staminaCost; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryStartGrinding>d__60 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		public bool full; //Field offset: 0x20
		[Nullable(0)]
		public FeatureAutoGrinding <>4__this; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		public bool isUI; //Field offset: 0x38
		private int <staminaCost>5__2; //Field offset: 0x3C
		private Awaiter <>u__1; //Field offset: 0x40
		[Nullable(0)]
		private IConfigDungeonChapter <chapter>5__3; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly List<Int32> BaseEquipmentsRankParams; //Field offset: 0x0
	private IFeatureBattle _featureBattle; //Field offset: 0x10
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x18
	private IFeatureApplication _featureApplication; //Field offset: 0x20
	private IFeatureShopPacks _featureShopPacks; //Field offset: 0x28
	private IFeatureDecks _featureDecks; //Field offset: 0x30
	private IFeatureRewards _featureRewards; //Field offset: 0x38
	private IFeatureAdInterstitial _featureAdInterstitial; //Field offset: 0x40
	private IFeatureCampaign _featureCampaign; //Field offset: 0x48
	private IFeatureDungeons _featureDungeons; //Field offset: 0x50
	private bool _waitAdInterstitial; //Field offset: 0x58
	[CompilerGenerated]
	private AutoGrindingState <State>k__BackingField; //Field offset: 0x5C
	private bool _dontStopFightIfDefeat; //Field offset: 0x60
	private bool _dontStopFightIfMaxLevel; //Field offset: 0x61
	private bool _autoRefillStamina; //Field offset: 0x62
	private readonly List<Int32> _equipmentsRankParams; //Field offset: 0x68
	private int _battleSettingCount; //Field offset: 0x70
	private int _battleCount; //Field offset: 0x74
	private int _battleCompleteCount; //Field offset: 0x78
	private int _battleWinsCount; //Field offset: 0x7C
	private int _battleLosesCount; //Field offset: 0x80
	private readonly List<IDeckCard> _cards; //Field offset: 0x88
	private readonly List<IDataModelItem> _levelLoot; //Field offset: 0x90
	private readonly Dictionary<String, ICardLevelProgress> _cardUpgradeProgresses; //Field offset: 0x98

	public override bool AutoRefillStamina
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public override int BattleCompleteCount
	{
		 get { } //Length: 8
	}

	public override int BattleCount
	{
		 get { } //Length: 8
	}

	public override int BattleLosesCount
	{
		 get { } //Length: 8
	}

	public override int BattleSettingCount
	{
		 get { } //Length: 24
		 set { } //Length: 8
	}

	public override int BattleWinsCount
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDeckCard> Cards
	{
		 get { } //Length: 8
	}

	public override IReadOnlyDictionary<String, ICardLevelProgress> CardUpgradeProgresses
	{
		 get { } //Length: 8
	}

	public override bool DontStopFightIfDefeat
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public override bool DontStopFightIfMaxLevel
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public override IReadOnlyList<Int32> EquipmentsRankParams
	{
		 get { } //Length: 8
	}

	public override bool IsActiveGrindingState
	{
		 get { } //Length: 20
	}

	public override IReadOnlyList<IDataModelItem> LevelLoot
	{
		 get { } //Length: 8
	}

	public private override AutoGrindingState State
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static FeatureAutoGrinding() { }

	public FeatureAutoGrinding() { }

	public List<IDataModelItem> AutoSellEquipment(IReadOnlyList<IDataModelItem> loot, IReadOnlyList<Int32> itemRanks) { }

	[AsyncStateMachine(typeof(<CampaignInstantBattles>d__88))]
	private UniTask CampaignInstantBattles(int count, CancellationToken token) { }

	[AsyncStateMachine(typeof(<DungeonsInstantBattles>d__89))]
	private UniTask DungeonsInstantBattles(int count, CancellationToken token) { }

	private void FinishGrinding() { }

	public override bool get_AutoRefillStamina() { }

	public override int get_BattleCompleteCount() { }

	public override int get_BattleCount() { }

	public override int get_BattleLosesCount() { }

	public override int get_BattleSettingCount() { }

	public override int get_BattleWinsCount() { }

	public override IReadOnlyList<IDeckCard> get_Cards() { }

	public override IReadOnlyDictionary<String, ICardLevelProgress> get_CardUpgradeProgresses() { }

	public override bool get_DontStopFightIfDefeat() { }

	public override bool get_DontStopFightIfMaxLevel() { }

	public override IReadOnlyList<Int32> get_EquipmentsRankParams() { }

	public override bool get_IsActiveGrindingState() { }

	public override IReadOnlyList<IDataModelItem> get_LevelLoot() { }

	[CompilerGenerated]
	public override AutoGrindingState get_State() { }

	public override int GetFullStaminaCostByMode(int battleCount) { }

	private IReadOnlyList<IDeckCard> GetSelectDeckCards() { }

	public override int GetSkipTicketCount() { }

	public override int GetStaminaCostByMode() { }

	public override int GetStaminaCount() { }

	[AsyncStateMachine(typeof(<InstantBattles>d__86))]
	public override UniTask InstantBattles(CancellationToken token) { }

	public override bool IsPossibleStart() { }

	private void NormalizeBattleSettingCount() { }

	private void OnAfterInterstitial() { }

	private void OnAutoGrindingResult() { }

	public override void OnBattleDefeat() { }

	public override void OnBattleVictory() { }

	public virtual void OnInitialized() { }

	public override void ResetParameters() { }

	private void SaveBattleCardUpgradeProgresses(Dictionary<String, ICardLevelProgress> progresses) { }

	public override void SaveBattleData(DungeonsFinishBattleRequest request) { }

	public override void SaveBattleData(IReadOnlyList<IDataModelItem> loot, CampaignFinishBattleRequest request) { }

	private void SendSkipBattleStart() { }

	public override void set_AutoRefillStamina(bool value) { }

	public override void set_BattleSettingCount(int value) { }

	public override void set_DontStopFightIfDefeat(bool value) { }

	public override void set_DontStopFightIfMaxLevel(bool value) { }

	[CompilerGenerated]
	private void set_State(AutoGrindingState value) { }

	public override void SetEquipmentsRankParams(int param) { }

	public override void SetEquipmentsRankParamsMax() { }

	public override void SetEquipmentsRankParamsMin() { }

	[AsyncStateMachine(typeof(<StartBattle>d__62))]
	private UniTask StartBattle(string place, bool full, bool isUI, CancellationToken token) { }

	private void StartGrinding() { }

	[AsyncStateMachine(typeof(<StartGrinding>d__61))]
	private UniTask StartGrinding(string place, bool full, bool isUI, CancellationToken token) { }

	public override bool StateEquipmentsRankParam(int param) { }

	[AsyncStateMachine(typeof(<TryAutoRefillStamina>d__74))]
	private UniTask TryAutoRefillStamina(IFeaturePreBattleWindows featurePreBattleWindows, int staminaCost, CancellationToken token) { }

	public override void TryCancelGrindingOnAllCardMaxLevel() { }

	public override void TryCancelGrindingOnClickAutoPlay() { }

	public override void TryContinueGrinding(bool isShowStateWindow = true) { }

	[AsyncStateMachine(typeof(<TryStartGrinding>d__60))]
	[NullableContext(0)]
	public override UniTask<Int32> TryStartGrinding(bool full, bool isUI, CancellationToken token) { }

	public override void TryStopGrinding() { }

}

