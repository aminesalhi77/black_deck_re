namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
[UsedImplicitly]
public class FeatureLiveOps : FeatureBase, IFeatureLiveOps, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ILiveOpsEntity, Boolean> <>9__39_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<Boolean> <>9__63_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IConfigLiveOpsGroup, Int32> <>9__75_1; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__81_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IConfigLiveOpsGroup, String> <>9__82_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__87_0; //Field offset: 0x30
		[Nullable(0)]
		public static Func<ILiveOpsEntity, Int32> <>9__109_0; //Field offset: 0x38
		[Nullable(0)]
		public static Func<ILiveOpsEntity, Int64> <>9__109_1; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal bool <EndedPopUpClaimRewards>b__63_0() { }

		[NullableContext(0)]
		internal string <GetAlertCount>b__82_0(IConfigLiveOpsGroup g) { }

		[NullableContext(0)]
		internal bool <GetEventAlertCount>b__81_0(IDataModelMission mission) { }

		[NullableContext(0)]
		internal int <GetEventIconName>b__75_1(IConfigLiveOpsGroup g) { }

		[NullableContext(0)]
		internal bool <GetLiveOpsLockStatus>b__87_0(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <OnInvokeLiveOpsScoreChanged>b__39_0(ILiveOpsEntity p) { }

		[NullableContext(0)]
		internal int <SortEntries>b__109_0(ILiveOpsEntity e) { }

		[NullableContext(0)]
		internal long <SortEntries>b__109_1(ILiveOpsEntity e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		public LiveOpsEventType eventType; //Field offset: 0x10

		public <>c__DisplayClass47_0() { }

		internal bool <GetActiveLiveOpsEventByType>b__0(IConfigLiveOpsEvent x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		public LiveOpsEventType eventType; //Field offset: 0x10

		public <>c__DisplayClass48_0() { }

		internal bool <GetActiveLiveOpsEventsByType>b__0(IConfigLiveOpsEvent x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass69_0
	{
		[Nullable(0)]
		public string playerPlayFabId; //Field offset: 0x10

		public <>c__DisplayClass69_0() { }

		[NullableContext(0)]
		internal bool <GetLeaderboardPosition>b__0(ILiveOpsEntity e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass71_0
	{
		[Nullable(0)]
		public FeatureLiveOps <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IConfigLiveOpsEvent eventConfig; //Field offset: 0x18

		public <>c__DisplayClass71_0() { }

		[NullableContext(2)]
		internal IBaseWindow <GoToEvent>b__0() { }

		[NullableContext(2)]
		internal IBaseWindow <GoToEvent>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass72_0
	{
		[Nullable(0)]
		public FeatureLiveOps <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IConfigLiveOpsEvent shopEventConfig; //Field offset: 0x18

		public <>c__DisplayClass72_0() { }

		internal DateTime <OpenLiveOpsShop>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass76_0
	{
		[Nullable(0)]
		public string groupId; //Field offset: 0x10

		public <>c__DisplayClass76_0() { }

		[NullableContext(0)]
		internal bool <IsEventGroupActiveAndUnlocked>b__0(IConfigLiveOpsGroup g) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass83_0
	{
		[Nullable(0)]
		public string groupId; //Field offset: 0x10

		public <>c__DisplayClass83_0() { }

		[NullableContext(0)]
		internal bool <GetGroupAlertCount>b__0(IConfigLiveOpsGroup g) { }

	}

	[CompilerGenerated]
	private struct <AsyncStartedPopUpShowed>d__62 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public FeatureLiveOps <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string id; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CheckToClaimSummonGuaranteedCard>d__93 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLiveOps <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		private IEnumerator<KeyValuePair`2<String, IDataModelLiveOps>> <>7__wrap1; //Field offset: 0x28
		[Nullable(0)]
		private IConfigLiveOpsEvent <liveOpsConfig>5__3; //Field offset: 0x30
		[Nullable(0)]
		private SummonLiveOpsClaimRewardRequest <request>5__4; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<SummonLiveOpsClaimRewardRequest> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <EndedPopUpClaimRewards>d__63 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string id; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public FeatureLiveOps <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestLiveOpsEndedPopup> <>u__1; //Field offset: 0x30
		private Awaiter <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <EndedPopUpEmptyRewards>d__64 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLiveOps <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string id; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestLiveOpsEndedEmptyPopup> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnLiveOpsEndedAsync>d__43 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLiveOps <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IDataEventLiveOpsEnded eventLiveOpsEnded; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private int <position>5__2; //Field offset: 0x30
		private int <points>5__3; //Field offset: 0x34
		[Nullable(0)]
		private IConfigLiveOpsEvent <eventConfig>5__4; //Field offset: 0x38
		private bool <isDefaultPurchased>5__5; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestLiveOpsEnd> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryUpdateLeaderboard>d__99 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public FeatureLiveOps <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public string liveOpsId; //Field offset: 0x30
		public bool isLocalBoard; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateLeaderboard>d__100 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x20
		public bool isLocalBoard; //Field offset: 0x28
		[Nullable(0)]
		public string liveOpsId; //Field offset: 0x30
		public bool wasEnded; //Field offset: 0x38
		[Nullable(0)]
		public FeatureLiveOps <>4__this; //Field offset: 0x40
		private bool <isSuccess>5__2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		private Dictionary<String, List`1<ILiveOpsEntity>> <entriesByEventId>5__3; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataLiveOpsRequest> <>u__1; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultLiveOps>> <>u__2; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string LocalizeKey = "Windows.Event."; //Field offset: 0x0
	private const int UPDATE_LOCAL_LEADERBOARD_DELAY = 1000; //Field offset: 0x0
	private const int UPDATE_LEADERBOARD_DELAY = 5000; //Field offset: 0x0
	private const int FREQUENTLY_UPDATE_SECONDS_THRESHOLD = 120; //Field offset: 0x0
	[CompilerGenerated]
	private Action OnLiveOpsRefresh; //Field offset: 0x10
	[CompilerGenerated]
	private Action<String> OnLiveOpsStatusChanged; //Field offset: 0x18
	[CompilerGenerated]
	private Action<String> OnLiveOpsScoreChanged; //Field offset: 0x20
	private readonly Dictionary<String, List`1<ILiveOpsEntity>> _entries; //Field offset: 0x28
	private readonly Dictionary<String, Int32> _liveOpsGroups; //Field offset: 0x30
	private readonly HashSet<String> _endedLiveOpsIds; //Field offset: 0x38
	private IFeatureTimer _featureTimer; //Field offset: 0x40
	private IFeatureDecks _featureDecks; //Field offset: 0x48
	private IFeatureArena _featureArena; //Field offset: 0x50
	private IFeatureResources _featureResources; //Field offset: 0x58
	private IFeaturePlayer _featurePlayer; //Field offset: 0x60
	private IFeatureSubscribe _featureSubscribe; //Field offset: 0x68
	private IFeatureBattlePass _featureBattlePass; //Field offset: 0x70
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x78
	private IFeatureShopPacks _featureShopPacks; //Field offset: 0x80
	private IFeatureTrophyRoad _featureTrophyRoad; //Field offset: 0x88
	private IFeatureSeason _featureSeason; //Field offset: 0x90
	private IFeatureSummon _featureSummon; //Field offset: 0x98
	private IFeatureIAP _featureIAP; //Field offset: 0xA0
	private ILocalization _localization; //Field offset: 0xA8
	private DataFeatureLiveOps _dataFeatureLiveOps; //Field offset: 0xB0
	private DataFeatureRank _dataFeatureRank; //Field offset: 0xB8
	private UniTask _updateLeaderboardDelayTask; //Field offset: 0xC0

	public override event Action OnLiveOpsRefresh
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event Action<String> OnLiveOpsScoreChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<String> OnLiveOpsStatusChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override bool IsLocked
	{
		 get { } //Length: 216
	}

	public override IReadOnlyDictionary<String, List`1<IDataModelMission>> LiveOpsMissions
	{
		 get { } //Length: 28
	}

	public FeatureLiveOps() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetEventIconName>b__75_0(IConfigLiveOpsGroup group) { }

	[CompilerGenerated]
	public override void add_OnLiveOpsRefresh(Action value) { }

	[CompilerGenerated]
	public void add_OnLiveOpsScoreChanged(Action<String> value) { }

	[CompilerGenerated]
	public override void add_OnLiveOpsStatusChanged(Action<String> value) { }

	[AsyncStateMachine(typeof(<AsyncStartedPopUpShowed>d__62))]
	private UniTask AsyncStartedPopUpShowed(string id, CancellationToken token) { }

	[AsyncStateMachine(typeof(<CheckToClaimSummonGuaranteedCard>d__93))]
	public override UniTask CheckToClaimSummonGuaranteedCard(CancellationToken token) { }

	public override void DisableAnnouncedAlert(string eventId) { }

	public override void DisableNewAlert(string eventId) { }

	[AsyncStateMachine(typeof(<EndedPopUpClaimRewards>d__63))]
	public override UniTask EndedPopUpClaimRewards(string id, CancellationToken token) { }

	[AsyncStateMachine(typeof(<EndedPopUpEmptyRewards>d__64))]
	public override UniTask EndedPopUpEmptyRewards(string id, CancellationToken token) { }

	public override bool get_IsLocked() { }

	public override IReadOnlyDictionary<String, List`1<IDataModelMission>> get_LiveOpsMissions() { }

	public override IConfigLiveOpsEvent GetActiveBattlePassEvent() { }

	[NullableContext(2)]
	public override IConfigLiveOpsEvent GetActiveLiveOpsEventByType(LiveOpsEventType eventType) { }

	public IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEvents(Func<IConfigLiveOpsEvent, Boolean> condition) { }

	public override IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEventsByType(LiveOpsEventType eventType) { }

	public override string GetActiveSummonLiveOps(string summonType, LiveOpsEventType type) { }

	public override int GetAlertCount() { }

	public override ValueTuple<LiveOpsEventType, String> GetAlertStatus(string summonType) { }

	public override IReadOnlyList<IDataModelItem> GetAllRewards(string id) { }

	public override string GetAnnouncementTime(string id) { }

	public Color GetBackListImageColor(string id) { }

	public override int GetEventAlertCount(string eventId) { }

	public override IConfigLiveOpsEvent GetEventConfig(string eventId) { }

	[NullableContext(2)]
	public override DateTime GetEventEndTime(IConfigLiveOpsEvent eventConfig) { }

	public override DateTime GetEventEndTime(string eventId) { }

	public override IConfigLiveOpsGroup GetEventGroup(string eventId) { }

	public override string GetEventIconName() { }

	private int GetFeaturedSummonAlert(IConfigLiveOpsEvent liveOpsConfig) { }

	public override int GetGroupAlertCount(string groupId) { }

	public override string GetLastTime(string id) { }

	public override IReadOnlyList<ILiveOpsEntity> GetLeaderboardEntries(string liveOpsId) { }

	public override IConfigLiveOpsLeaderboard GetLeaderboardLoot(IReadOnlyList<IConfigLiveOpsLeaderboard> liveOpsLeaderboardsConfig, int position) { }

	public override int GetLeaderboardPosition(string id) { }

	public override string GetListSpriteName(string id) { }

	public override string GetLiveOpsAnnouncementTitle(string id) { }

	public override string GetLiveOpsDescription(string id) { }

	public override IEnumerable<IConfigLiveOpsEvent> GetLiveOpsEventsByCondition(Func<IConfigLiveOpsEvent, Boolean> condition) { }

	public override LiveOpsEventType GetLiveOpsEventType(string id) { }

	public override IReadOnlyList<IConfigLiveOpsGroup> GetLiveOpsGroups() { }

	[NullableContext(2)]
	public override IReadOnlyList<String> GetLiveOpsIdsByGroupId(string groupId) { }

	public override string GetLiveOpsLabel1(string id) { }

	public override string GetLiveOpsLabel2(string id) { }

	public override int GetLiveOpsLeaderboardGroup(string id) { }

	public override LiveOpsLockStatus GetLiveOpsLockStatus(string id) { }

	public override IReadOnlyList<IDataModelMission> GetLiveOpsMissionsByType(string id, MissionType missionType) { }

	public string GetLiveOpsPointsIcon(string id) { }

	public override LiveOpsStatus GetLiveOpsStatus(string id) { }

	public override string GetLocalizationKey(string id) { }

	public override ValueTuple<LiveOpsEventType, String> GetMainMenuSummonAlertStatus() { }

	public override int GetPoints(string eventId) { }

	public override string GetPopupSpriteName(string id) { }

	public override string GetPostLeaderboardTime(string id) { }

	public override IDataModelItem GetReward(string eventId) { }

	public override ILiveOpsEntity GetSelfLeaderboardEntry(string id) { }

	[NullableContext(2)]
	private int GetShopAlert(IConfigLiveOpsEvent liveOpsConfig) { }

	public override IConfigLiveOpsEvent GetShopEventConfig(IConfigLiveOpsEvent eventConfig) { }

	private DateTime GetShopRefreshTime(string eventId) { }

	public long GetUpdateTime(string eventId) { }

	public override void GoToEvent(string id) { }

	public override bool IsAvailableEvent(string eventId) { }

	public override bool IsEventActiveAndAvailable(string eventId) { }

	[NullableContext(2)]
	public override bool IsEventGroupActiveAndUnlocked(IConfigLiveOpsGroup group) { }

	[NullableContext(2)]
	public override bool IsEventGroupActiveAndUnlocked(string groupId) { }

	public override bool IsGodsEvent(string id) { }

	private bool IsLockedByNewbieFeature(IConfigLiveOpsEvent checkConfig) { }

	private bool IsNeedAnnouncementLetter(string eventId) { }

	[NullableContext(2)]
	public bool IsRegularGroup(IConfigLiveOpsGroup group) { }

	public override bool NeedSyncDataFrequently() { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	private void OnInvokeLiveOpsRefresh(IEventBase eventBase) { }

	private void OnInvokeLiveOpsScoreChanged(IEventBase eventBase) { }

	private void OnInvokeLiveOpsStatusChanged(IEventBase eventBase) { }

	private void OnLiveOpsEnded(IEventBase eventBase) { }

	[AsyncStateMachine(typeof(<OnLiveOpsEndedAsync>d__43))]
	private UniTask OnLiveOpsEndedAsync(IDataEventLiveOpsEnded eventLiveOpsEnded, CancellationToken token) { }

	public override void OpenLiveOpsShop(IConfigLiveOpsEvent eventConfig) { }

	public override void OpenStartedPopUp(string id, bool iiShowedCheaterDetected) { }

	[CompilerGenerated]
	public override void remove_OnLiveOpsRefresh(Action value) { }

	[CompilerGenerated]
	public void remove_OnLiveOpsScoreChanged(Action<String> value) { }

	[CompilerGenerated]
	public override void remove_OnLiveOpsStatusChanged(Action<String> value) { }

	private IEnumerable<ILiveOpsEntity> SortEntries(IEnumerable<ILiveOpsEntity> entries) { }

	public override void StartedPopUpShowed(string id) { }

	public override bool TryGetLiveOpsCurrency(string groupId, out ResourceType currency) { }

	[AsyncStateMachine(typeof(<TryUpdateLeaderboard>d__99))]
	[NullableContext(0)]
	public override UniTask<Boolean> TryUpdateLeaderboard(string liveOpsId, bool isLocalBoard, CancellationToken token) { }

	[AsyncStateMachine(typeof(<UpdateLeaderboard>d__100))]
	[NullableContext(0)]
	public override UniTask<Boolean> UpdateLeaderboard(string liveOpsId, bool isLocalBoard, CancellationToken token, bool wasEnded = false) { }

}

