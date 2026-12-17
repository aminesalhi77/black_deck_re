namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureLiveOps : DataFeatureBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigMission, Int32> <>9__14_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__20_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetLiveOpsLockStatus>b__20_0(IDeckCard c) { }

		[NullableContext(0)]
		internal int <UpdateMissionData>b__14_0(IConfigMission x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public HashSet<Int32> hashSetIds; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal bool <UpdateMissionData>b__1(IDataModelMission mission) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public MissionType missionType; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		internal bool <GetLiveOpsMissionsByType>b__0(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public LiveOpsEventType eventType; //Field offset: 0x10

		public <>c__DisplayClass24_0() { }

		internal bool <GetActiveLiveOpsEventsByType>b__0(IConfigLiveOpsEvent x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		[Nullable(0)]
		public string groupId; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<IConfigLiveOpsEvent, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass29_0() { }

		internal bool <TryGetLiveOpsCurrency>b__0(IConfigLiveOpsEvent x) { }

	}

	[CompilerGenerated]
	private sealed class <GetActiveLiveOpsEvents>d__25 : IEnumerable<IConfigLiveOpsEvent>, IEnumerable, IEnumerator<IConfigLiveOpsEvent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IConfigLiveOpsEvent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public DataFeatureLiveOps <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Func<IConfigLiveOpsEvent, Boolean> condition; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<IConfigLiveOpsEvent, Boolean> <>3__condition; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<String> <>7__wrap1; //Field offset: 0x40

		private override IConfigLiveOpsEvent System.Collections.Generic.IEnumerator<BlackDeck.IConfigLiveOpsEvent>.Current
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
		public <GetActiveLiveOpsEvents>d__25(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IConfigLiveOpsEvent> System.Collections.Generic.IEnumerable<BlackDeck.IConfigLiveOpsEvent>.GetEnumerator() { }

		[DebuggerHidden]
		private override IConfigLiveOpsEvent System.Collections.Generic.IEnumerator<BlackDeck.IConfigLiveOpsEvent>.get_Current() { }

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
	private sealed class <GetLiveOpsEventsByCondition>d__17 : IEnumerable<IConfigLiveOpsEvent>, IEnumerable, IEnumerator<IConfigLiveOpsEvent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IConfigLiveOpsEvent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public DataFeatureLiveOps <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Func<IConfigLiveOpsEvent, Boolean> condition; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<IConfigLiveOpsEvent, Boolean> <>3__condition; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<String> <>7__wrap1; //Field offset: 0x40

		private override IConfigLiveOpsEvent System.Collections.Generic.IEnumerator<BlackDeck.IConfigLiveOpsEvent>.Current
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
		public <GetLiveOpsEventsByCondition>d__17(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IConfigLiveOpsEvent> System.Collections.Generic.IEnumerable<BlackDeck.IConfigLiveOpsEvent>.GetEnumerator() { }

		[DebuggerHidden]
		private override IConfigLiveOpsEvent System.Collections.Generic.IEnumerator<BlackDeck.IConfigLiveOpsEvent>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private DataFeatureDecks _featureDecks; //Field offset: 0x20
	private DataFeatureArena _featureArena; //Field offset: 0x28
	private DataFeatureSeason _featureSeason; //Field offset: 0x30
	private DataFeaturePlayer _featurePlayer; //Field offset: 0x38
	private DataFeatureCardCollection _featureCardCollection; //Field offset: 0x40
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x48
	private readonly Dictionary<String, List`1<IDataModelMission>> _missions; //Field offset: 0x50

	public bool IsLocked
	{
		 get { } //Length: 84
	}

	private IConfigLiveOps LiveOpsConfig
	{
		private get { } //Length: 284
	}

	public IReadOnlyDictionary<String, List`1<IDataModelMission>> LiveOpsMissions
	{
		 get { } //Length: 100
	}

	public DataFeatureLiveOps() { }

	public bool get_IsLocked() { }

	private IConfigLiveOps get_LiveOpsConfig() { }

	public IReadOnlyDictionary<String, List`1<IDataModelMission>> get_LiveOpsMissions() { }

	[IteratorStateMachine(typeof(<GetActiveLiveOpsEvents>d__25))]
	public IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEvents(Func<IConfigLiveOpsEvent, Boolean> condition) { }

	public IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEventsByType(LiveOpsEventType eventType) { }

	public string GetActiveSummonLiveOps(string summonType, LiveOpsEventType type) { }

	public IConfigLiveOpsEvent GetEventConfig(string eventId) { }

	public IConfigLiveOpsGroup GetEventGroup(string eventId) { }

	[IteratorStateMachine(typeof(<GetLiveOpsEventsByCondition>d__17))]
	public IEnumerable<IConfigLiveOpsEvent> GetLiveOpsEventsByCondition(Func<IConfigLiveOpsEvent, Boolean> condition) { }

	[NullableContext(2)]
	public IReadOnlyList<String> GetLiveOpsIdsByGroupId(string groupId) { }

	public LiveOpsLockStatus GetLiveOpsLockStatus(string id) { }

	public IReadOnlyList<IDataModelMission> GetLiveOpsMissionsByType(string id, MissionType missionType) { }

	public LiveOpsStatus GetLiveOpsStatus(string id) { }

	public int GetPoints(string eventId) { }

	public bool IsAvailableEvent(string eventId) { }

	public bool IsEventActiveAndAvailable(string eventId) { }

	[NullableContext(2)]
	public bool IsEventGroupActiveAndUnlocked(IConfigLiveOpsGroup group) { }

	private bool IsLockedByNewbieFeature(IConfigLiveOpsEvent checkConfig) { }

	[NullableContext(2)]
	public bool IsRegularGroup(IConfigLiveOpsGroup group) { }

	internal virtual void OnInitialize(IDataContext context) { }

	public bool TryGetLiveOpsCurrency(string groupId, out ResourceType currency) { }

	private void UpdateMissionData() { }

}

