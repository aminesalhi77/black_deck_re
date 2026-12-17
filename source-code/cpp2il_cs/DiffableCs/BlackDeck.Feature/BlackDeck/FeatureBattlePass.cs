namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class FeatureBattlePass : FeatureBase, IFeatureBattlePass, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigLiveOpsEvent, Boolean> <>9__72_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__73_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetSeasonByTournamentId>b__72_0(IConfigLiveOpsEvent c) { }

		[NullableContext(0)]
		internal bool <IsLootContainsCardSkin>b__73_0(IDataModelMission mission) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass72_0
	{
		[Nullable(0)]
		public string tournamentId; //Field offset: 0x10

		public <>c__DisplayClass72_0() { }

		[NullableContext(0)]
		internal bool <GetSeasonByTournamentId>b__1(IConfigLiveOpsEvent s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass73_0
	{
		[Nullable(0)]
		public string cardSkinId; //Field offset: 0x10
		[Nullable(0)]
		public Func<IDataModelItem, Boolean> <>9__1; //Field offset: 0x18

		public <>c__DisplayClass73_0() { }

		[NullableContext(0)]
		internal bool <IsLootContainsCardSkin>b__1(IDataModelItem r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass80_0
	{
		[Nullable(0)]
		public IConfigLiveOpsEvent eventConfig; //Field offset: 0x10

		public <>c__DisplayClass80_0() { }

		[NullableContext(0)]
		internal bool <OnLiveOpsStatusChanged>b__0(IDataOfferActive x) { }

		[NullableContext(0)]
		internal bool <OnLiveOpsStatusChanged>b__1(IDataOfferActive x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass81_0
	{
		public int targetValue; //Field offset: 0x10

		public <>c__DisplayClass81_0() { }

		[NullableContext(0)]
		internal bool <CreateMissionsDictionary>b__0(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <CreateMissionsDictionary>b__1(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <CreateMissionsDictionary>b__2(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private struct <ClaimAllProcess>d__68 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattlePass <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private int <lastLevel>5__2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<IDataModelItem> <rewards>5__3; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x38
		private int <i>5__4; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<IDataModelMission> <>7__wrap4; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ClaimProcess>d__67 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattlePass <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IDataModelMission mission; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		public int level; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ClaimProcess>d__77 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattlePass <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyCollection<IDataModelMission> missions; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <GetUnclaimedMissions>d__78 : IEnumerable<IDataModelMission>, IEnumerable, IEnumerator<IDataModelMission>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IDataModelMission <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private int startIndex; //Field offset: 0x24
		public int <>3__startIndex; //Field offset: 0x28
		[Nullable(0)]
		public FeatureBattlePass <>4__this; //Field offset: 0x30
		private int endIndex; //Field offset: 0x38
		public int <>3__endIndex; //Field offset: 0x3C
		private int <i>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<IDataModelMission> <>7__wrap2; //Field offset: 0x48

		private override IDataModelMission System.Collections.Generic.IEnumerator<BlackDeck.IDataModelMission>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetUnclaimedMissions>d__78(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IDataModelMission> System.Collections.Generic.IEnumerable<BlackDeck.IDataModelMission>.GetEnumerator() { }

		[DebuggerHidden]
		private override IDataModelMission System.Collections.Generic.IEnumerator<BlackDeck.IDataModelMission>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <SetupSeason>d__83 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattlePass <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<AddOfferRequest> <>u__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataBattlePassInitRequest> <>u__3; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateTournamentData>d__84 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattlePass <>4__this; //Field offset: 0x18
		public int income; //Field offset: 0x20
		public SourceData source; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataBattlePassTournamentUpdateRequest> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action<String> OnExpReceived; //Field offset: 0x10
	[CompilerGenerated]
	private Action<String> OnPassPurchased; //Field offset: 0x18
	[CompilerGenerated]
	private Action<String> OnSeasonStarted; //Field offset: 0x20
	[CompilerGenerated]
	private Action<String> OnSeasonFinished; //Field offset: 0x28
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x30
	private IFeatureIAP _featureIAP; //Field offset: 0x38
	private IFeatureOffers _featureOffers; //Field offset: 0x40
	private IFeatureMissions _featureMissions; //Field offset: 0x48
	private IFeatureRewards _featureRewards; //Field offset: 0x50
	private DataFeatureBattlePass _dataFeatureBattlePass; //Field offset: 0x58
	private IDataOfferActive _defaultOffer; //Field offset: 0x60
	private IDataOfferActive _premiumOffer; //Field offset: 0x68

	public event Action<String> OnExpReceived
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<String> OnPassPurchased
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<String> OnSeasonFinished
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<String> OnSeasonStarted
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public private override int CurrentLevel
	{
		 get { } //Length: 28
		private set { } //Length: 28
	}

	public override int FirstBonusLevel
	{
		 get { } //Length: 28
	}

	public private override bool IsDefaultPass
	{
		 get { } //Length: 28
		private set { } //Length: 32
	}

	public private override bool IsPremiumPass
	{
		 get { } //Length: 28
		private set { } //Length: 32
	}

	public override IReadOnlyDictionary<Int32, List`1<IDataModelMission>> MissionsByLevel
	{
		 get { } //Length: 28
	}

	public override int RewardPanelLevel
	{
		 get { } //Length: 320
	}

	[Nullable(2)]
	public private override IConfigLiveOpsEvent SeasonConfig
	{
		[NullableContext(2)]
		 get { } //Length: 28
		[NullableContext(2)]
		private set { } //Length: 28
	}

	[Nullable(2)]
	private IDataModelLiveOps SeasonData
	{
		[NullableContext(2)]
		private get { } //Length: 28
		[NullableContext(2)]
		private set { } //Length: 28
	}

	[Nullable(2)]
	public private override IConfigLiveOpsEvent TournamentConfig
	{
		[NullableContext(2)]
		 get { } //Length: 28
		[NullableContext(2)]
		private set { } //Length: 28
	}

	[Nullable(2)]
	private IDataModelLiveOps TournamentData
	{
		[NullableContext(2)]
		private get { } //Length: 28
		[NullableContext(2)]
		private set { } //Length: 28
	}

	public FeatureBattlePass() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetUncollectedMissions>b__62_0(IDataModelMission m) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetUncollectedMissions>b__62_1(IDataModelMission m) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetUncollectedMissions>b__62_2(IDataModelMission m) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <SetSeasonConfig>b__76_0(IDataOfferActive o) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <SetSeasonConfig>b__76_1(IDataOfferActive o) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <ShowDefaultOfferPopUp>b__46_0(IDataOfferActive o) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <ShowPremiumOfferPopUp>b__45_0(IDataOfferActive o) { }

	[CompilerGenerated]
	public void add_OnExpReceived(Action<String> value) { }

	[CompilerGenerated]
	public override void add_OnPassPurchased(Action<String> value) { }

	[CompilerGenerated]
	public override void add_OnSeasonFinished(Action<String> value) { }

	[CompilerGenerated]
	public override void add_OnSeasonStarted(Action<String> value) { }

	private void AddNotNullValue(List<IDataModelMission> rewards, IDataModelMission mission) { }

	[AsyncStateMachine(typeof(<ClaimAllProcess>d__68))]
	public override UniTask ClaimAllProcess(CancellationToken token) { }

	[AsyncStateMachine(typeof(<ClaimProcess>d__67))]
	public override UniTask ClaimProcess(IDataModelMission mission, int level, CancellationToken token) { }

	[AsyncStateMachine(typeof(<ClaimProcess>d__77))]
	private UniTask<IReadOnlyList`1<IDataModelItem>> ClaimProcess(IReadOnlyCollection<IDataModelMission> missions, CancellationToken token) { }

	private void CreateMissionsDictionary() { }

	public override int get_CurrentLevel() { }

	public override int get_FirstBonusLevel() { }

	public override bool get_IsDefaultPass() { }

	public override bool get_IsPremiumPass() { }

	public override IReadOnlyDictionary<Int32, List`1<IDataModelMission>> get_MissionsByLevel() { }

	public override int get_RewardPanelLevel() { }

	[NullableContext(2)]
	public override IConfigLiveOpsEvent get_SeasonConfig() { }

	[NullableContext(2)]
	private IDataModelLiveOps get_SeasonData() { }

	[NullableContext(2)]
	public override IConfigLiveOpsEvent get_TournamentConfig() { }

	[NullableContext(2)]
	private IDataModelLiveOps get_TournamentData() { }

	public override int GetAlertCount() { }

	public override float GetCurrentLevelProgress() { }

	public override IEventTime GetEventTime() { }

	public override int GetLevelPoints() { }

	public override int GetLevelRewardIndex(int index) { }

	public override int GetMaxLevel() { }

	public override int GetNextRewardIndex() { }

	public override int GetPoints() { }

	public override IConfigLiveOpsEvent GetSeasonByTournamentId(string tournamentId) { }

	public override string GetSeasonName() { }

	public override int GetTournamentAlertCount() { }

	[IteratorStateMachine(typeof(<GetUnclaimedMissions>d__78))]
	private IEnumerable<IDataModelMission> GetUnclaimedMissions(int startIndex, int endIndex) { }

	public override IEnumerable<IDataModelMission> GetUnclaimedMissions() { }

	public IReadOnlyList<IDataModelMission> GetUncollectedMissions() { }

	public override void Initialize() { }

	public void InvokeExpReceivedEvent(int count, SourceData source, IGameRandom random) { }

	public override bool IsActive() { }

	private bool IsCompleted() { }

	public override bool IsDisplayMode() { }

	public override bool IsLootContainsCardSkin(string cardSkinId) { }

	public bool IsOfferAvailable(string offerId) { }

	public bool IsTournamentActive() { }

	public override bool IsTournamentUnlocked() { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	private void OnLiveOpsStatusChanged(string id) { }

	[NullableContext(2)]
	private void OnProductPurchased(NetworkInventoryItem product) { }

	[CompilerGenerated]
	public void remove_OnExpReceived(Action<String> value) { }

	[CompilerGenerated]
	public override void remove_OnPassPurchased(Action<String> value) { }

	[CompilerGenerated]
	public override void remove_OnSeasonFinished(Action<String> value) { }

	[CompilerGenerated]
	public override void remove_OnSeasonStarted(Action<String> value) { }

	private void set_CurrentLevel(int value) { }

	private void set_IsDefaultPass(bool value) { }

	private void set_IsPremiumPass(bool value) { }

	[NullableContext(2)]
	private void set_SeasonConfig(IConfigLiveOpsEvent value) { }

	[NullableContext(2)]
	private void set_SeasonData(IDataModelLiveOps value) { }

	[NullableContext(2)]
	private void set_TournamentConfig(IConfigLiveOpsEvent value) { }

	[NullableContext(2)]
	private void set_TournamentData(IDataModelLiveOps value) { }

	[NullableContext(2)]
	private void SetSeasonConfig(IConfigLiveOpsEvent eventConfig = null) { }

	[AsyncStateMachine(typeof(<SetupSeason>d__83))]
	private UniTask SetupSeason(CancellationToken token) { }

	public override void ShowDefaultOfferPopUp() { }

	public override void ShowPremiumOfferPopUp() { }

	private void TournamentUpdateHandler(IEventBase eventBase) { }

	[AsyncStateMachine(typeof(<UpdateTournamentData>d__84))]
	private UniTask UpdateTournamentData(int income, SourceData source, CancellationToken token) { }

}

