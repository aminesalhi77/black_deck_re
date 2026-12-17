namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureMissions : FeatureBase, IFeatureMissions, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__10_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__12_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__17_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__17_3; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDataModelItem, Int32> <>9__17_4; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IDataModelMission, IConfigMission> <>9__17_1; //Field offset: 0x30
		[Nullable(0)]
		public static Func<IDataModelMission, String> <>9__17_5; //Field offset: 0x38
		[Nullable(0)]
		public static Func<Boolean> <>9__17_2; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <get_NotClaimedMissions>b__10_0(IDataModelMission mission) { }

		[NullableContext(0)]
		internal bool <get_NotCompleteMissions>b__12_0(IDataModelMission mission) { }

		[NullableContext(0)]
		internal bool <MissionsClaim>b__17_0(IDataModelItem l) { }

		[NullableContext(0)]
		internal IConfigMission <MissionsClaim>b__17_1(IDataModelMission m) { }

		internal bool <MissionsClaim>b__17_2() { }

		[NullableContext(0)]
		internal bool <MissionsClaim>b__17_3(IDataModelItem l) { }

		[NullableContext(0)]
		internal int <MissionsClaim>b__17_4(IDataModelItem i) { }

		[NullableContext(0)]
		internal string <MissionsClaim>b__17_5(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public MissionType missionType; //Field offset: 0x10

		public <>c__DisplayClass24_0() { }

		internal bool <GetUnclaimedMissionsCount>b__0(IDataModelMission m) { }

		internal bool <GetUnclaimedMissionsCount>b__1(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_1
	{
		public int tier; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass24_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass24_1() { }

		internal bool <GetUnclaimedMissionsCount>b__2(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_2
	{
		public int tier; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass24_0 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass24_2() { }

		internal bool <GetUnclaimedMissionsCount>b__3(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_3
	{
		public int tier; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass24_0 CS$<>8__locals3; //Field offset: 0x18

		public <>c__DisplayClass24_3() { }

		internal bool <GetUnclaimedMissionsCount>b__4(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public MissionType missionType; //Field offset: 0x10

		public <>c__DisplayClass25_0() { }

		internal bool <HasUnclaimedMissions>b__0(IDataModelMission m) { }

		internal bool <HasUnclaimedMissions>b__1(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_1
	{
		public int tier; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass25_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass25_1() { }

		internal bool <HasUnclaimedMissions>b__2(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_2
	{
		public int tier; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass25_0 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass25_2() { }

		internal bool <HasUnclaimedMissions>b__3(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_3
	{
		public int tier; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass25_0 CS$<>8__locals3; //Field offset: 0x18

		public <>c__DisplayClass25_3() { }

		internal bool <HasUnclaimedMissions>b__4(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		[Nullable(0)]
		public string missionId; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		[NullableContext(0)]
		internal bool <GetMissionsById>b__0(IDataModelMission mission) { }

	}

	[CompilerGenerated]
	private struct <CheatCompleteMission>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string missionId; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<MissionCheatCompleteRequest> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <GetMissionsById>d__26 : IEnumerable<IDataModelMission>, IEnumerable, IEnumerator<IDataModelMission>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IDataModelMission <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<String> missionsId; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<String> <>3__missionsId; //Field offset: 0x30
		[Nullable(0)]
		public FeatureMissions <>4__this; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<String> <>7__wrap1; //Field offset: 0x40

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
		public <GetMissionsById>d__26(int <>1__state) { }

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
	private struct <MissionsClaim>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyCollection<IDataModelMission> missions; //Field offset: 0x20
		[Nullable(0)]
		public FeatureMissions <>4__this; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		public int coinsFactor; //Field offset: 0x38
		public bool isRewardFromAd; //Field offset: 0x3C
		private int <lootRandomSeed>5__2; //Field offset: 0x40
		[Nullable(0)]
		private MissionClaimRequest <request>5__3; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<MissionClaimRequest> <>u__2; //Field offset: 0x60
		private Awaiter <>u__3; //Field offset: 0x78

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IFeatureGuilds _featureGuilds; //Field offset: 0x10
	private IFeaturePlayer _featurePlayer; //Field offset: 0x18
	private DataFeatureMissions _dataFeatureMissions; //Field offset: 0x20
	[CompilerGenerated]
	private Action OnMissionsChanged; //Field offset: 0x28
	[CompilerGenerated]
	private Action<IConfigMission> OnMissionCompleted; //Field offset: 0x30

	public override event Action<IConfigMission> OnMissionCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnMissionsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override IEnumerable<IDataModelMission> NotClaimedMissions
	{
		 get { } //Length: 512
	}

	public override IEnumerable<IDataModelMission> NotCompleteMissions
	{
		 get { } //Length: 512
	}

	public FeatureMissions() { }

	[CompilerGenerated]
	public override void add_OnMissionCompleted(Action<IConfigMission> value) { }

	[CompilerGenerated]
	public override void add_OnMissionsChanged(Action value) { }

	[AsyncStateMachine(typeof(<CheatCompleteMission>d__18))]
	public override UniTask CheatCompleteMission(MissionType group, string missionId, CancellationToken token) { }

	public override IEnumerable<IDataModelMission> get_NotClaimedMissions() { }

	public override IEnumerable<IDataModelMission> get_NotCompleteMissions() { }

	public override IDataModelMission GetMission(Func<IDataModelMission, Boolean> predicate) { }

	public override IEnumerable<IDataModelMission> GetMissions(Func<IDataModelMission, Boolean> predicate) { }

	[IteratorStateMachine(typeof(<GetMissionsById>d__26))]
	private IEnumerable<IDataModelMission> GetMissionsById(IEnumerable<String> missionsId) { }

	public override int GetUnclaimedMissionsCount(MissionType missionType) { }

	public override bool HasUnclaimedMissions(MissionType missionType) { }

	private void InvokeOnMissionsChanged() { }

	public override bool IsMissionLock(MissionType type) { }

	public override UniTask<IReadOnlyList`1<IDataModelItem>> MissionClaim(MissionType group, string missionId, CancellationToken token, bool isRewardFromAd = false, int coinsFactor = 1) { }

	public override void MissionCompleted(IEventBase eventBase) { }

	public override void MissionRefresh() { }

	[AsyncStateMachine(typeof(<MissionsClaim>d__17))]
	public override UniTask<IReadOnlyList`1<IDataModelItem>> MissionsClaim(IReadOnlyCollection<IDataModelMission> missions, CancellationToken token, bool isRewardFromAd = false, int coinsFactor = 1) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnMissionCompleted(Action<IConfigMission> value) { }

	[CompilerGenerated]
	public override void remove_OnMissionsChanged(Action value) { }

}

