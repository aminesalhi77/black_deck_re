namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureNotifications : FeatureBase, IFeatureNotifications, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__23_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickNotificationWindow>b__23_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public int tabIndex; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_1
	{
		[Nullable(0)]
		public QuestsWindow questsWindow; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass23_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass23_1() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickNotificationWindow>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_2
	{
		[Nullable(0)]
		public ChallengesWindow challengesWindow; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass23_0 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass23_2() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickNotificationWindow>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		[Nullable(0)]
		public IDataModelItem newItem; //Field offset: 0x10

		public <>c__DisplayClass39_0() { }

		[NullableContext(0)]
		internal bool <ReceiveEventCurrency>b__0(IDataModelItem x) { }

	}

	[CompilerGenerated]
	private struct <TryShowNotificationWindowAsync>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public FeatureNotifications <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IFeatureGuilds _featureGuilds; //Field offset: 0x10
	private IFeaturePlayer _featurePlayer; //Field offset: 0x18
	private IFeatureMissions _featureMissions; //Field offset: 0x20
	private List<IDataModelMission> _completedMissions; //Field offset: 0x28
	private Dictionary<String, Int32> _eventScore; //Field offset: 0x30
	private Dictionary<String, Int32> _fragmentsDonations; //Field offset: 0x38
	private Dictionary<String, Int32> _eventSoftCurrency; //Field offset: 0x40
	private Dictionary<String, List`1<IDataModelItem>> _eventCurrency; //Field offset: 0x48
	private List<String> _lockWindows; //Field offset: 0x50
	private List<String> _openedWindows; //Field offset: 0x58
	private Dictionary<MissionType, Int32> _missionsTabs; //Field offset: 0x60
	private IDataModelMission _shownMission; //Field offset: 0x68
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private ValueTuple<String, Int32> _shownEventScore; //Field offset: 0x70
	private string _fragmentsCardId; //Field offset: 0x80

	public FeatureNotifications() { }

	private void DataEventGuildFragmentsHelpReceivedHandler(IEventBase eventBase) { }

	public override void MissionComplete(IDataModelMission mission) { }

	private void MissionCompleteHandler(IEventBase eventBase) { }

	private void OnAfterCloseWindow(IBaseWindow obj) { }

	private bool OnClickNotificationWindow() { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	private void OnOpenWindow(IBaseWindow obj) { }

	private void Prepare() { }

	private void ReceiveBattlePassExp(string eventId, int addedEventScore, SourceData source) { }

	private void ReceiveBattlePassExpHandler(IEventBase eventBase) { }

	public override void ReceiveEventCurrency(string eventId, IReadOnlyList<IDataModelItem> loot) { }

	private void ReceiveEventCurrencyHandler(IEventBase eventBase) { }

	public override void ReceiveEventScore(string eventId, int addedEventScore, SourceData source) { }

	private void ReceiveEventScoreHandler(IEventBase eventBase) { }

	private void ReceiveSoftCurrency(string eventId, int addedEventScore) { }

	private void ReceiveSoftCurrencyHandler(IEventBase eventBase) { }

	private void ShowEventScoreNotificationWindow(string eventId, int eventScore, IReadOnlyList<IDataModelItem> loot) { }

	private void ShowFragmentsReceivedNotificationWindow(string userName, int count) { }

	private void ShowMissionNotificationWindow(IDataModelMission mission) { }

	private void TryShowEventScoreNotificationWindow() { }

	private void TryShowFragmentsReceivedNotificationWindow() { }

	private void TryShowMissionNotificationWindow() { }

	private void TryShowNotificationWindow() { }

	[AsyncStateMachine(typeof(<TryShowNotificationWindowAsync>d__27))]
	private UniTask TryShowNotificationWindowAsync(CancellationToken token) { }

	private void TryShowSoftCurrencyNotificationWindow() { }

}

