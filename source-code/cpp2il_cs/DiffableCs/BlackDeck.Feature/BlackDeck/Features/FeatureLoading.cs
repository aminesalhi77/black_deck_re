namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
[UsedImplicitly]
public sealed class FeatureLoading : FeatureBase, IFeatureLoading, IFeature, ILoading
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Int64>, String> <>9__36_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Int64>, Int32> <>9__36_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, String> <>9__36_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, Boolean> <>9__36_3; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<PartialLoadProfileRequest> <>9__37_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <CopyFromPlayFab>b__36_0(KeyValuePair<String, Int64> statistic) { }

		[NullableContext(0)]
		internal int <CopyFromPlayFab>b__36_1(KeyValuePair<String, Int64> statistic) { }

		[NullableContext(0)]
		internal string <CopyFromPlayFab>b__36_2(KeyValuePair<String, String> pair) { }

		[NullableContext(0)]
		internal bool <CopyFromPlayFab>b__36_3(KeyValuePair<String, String> _) { }

		internal void <PartialLoadProfile>b__37_0(PartialLoadProfileRequest _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		[NullableContext(0)]
		internal bool <TaskComplete>b__0(FeatureLoadingTask task) { }

	}

	[CompilerGenerated]
	private struct <CopyFromPlayFab>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkContext playFabContext; //Field offset: 0x18
		[Nullable(0)]
		public NetworkContext nakamaContext; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private NetworkRequestBase2<NetworkResultEmpty> <avatarSyncRequest>5__2; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultProfileGet>> <>u__1; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultProfileSync>> <>u__2; //Field offset: 0x50
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__3; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Loading>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLoading <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PartialLoad>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLoading <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, String> remoteData; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PartialLoadProfile>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, String> partialRemoteData; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<PartialLoadProfileRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public const string KeyBundles = "Bundles"; //Field offset: 0x0
	[Nullable(2)]
	private static readonly ILogger Logger; //Field offset: 0x0
	public const string LoadBalancerSession = "LoadBalancerSession"; //Field offset: 0x0
	public const string KeyIsMissionTrigger = "MissionTrigger"; //Field offset: 0x0
	public const string KeyIsCreated = "LoginResult"; //Field offset: 0x0
	public const string InAppProductsConfig = "InAppProductsConfig"; //Field offset: 0x0
	public const string KeyGuids = "Guilds"; //Field offset: 0x0
	public const string KeySettings = "Settings"; //Field offset: 0x0
	public const string KeyData = "Data"; //Field offset: 0x0
	public const string KeyAbGroup = "ABGroup"; //Field offset: 0x0
	public const string KeyDecks = "Decks"; //Field offset: 0x0
	public static bool IsAlreadyStarted; //Field offset: 0x8
	[CompilerGenerated]
	private bool <IsProvideLocalData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsLoadingComplete>k__BackingField; //Field offset: 0x11
	private readonly Dictionary<String, Object> _data; //Field offset: 0x18
	private readonly List<FeatureLoadingTask> _tasks; //Field offset: 0x20
	[Nullable(2)]
	private CancellationTokenSource _cancellationTokenSourceLoad; //Field offset: 0x28

	public private override bool IsLoadingComplete
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public bool IsProvideLocalData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override IReadOnlyList<ILoadingTask> Tasks
	{
		 get { } //Length: 8
	}

	private static FeatureLoading() { }

	public FeatureLoading() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private UniTask <Loading>b__33_0(FeatureLoadingTask task) { }

	public void Banned() { }

	[AsyncStateMachine(typeof(<CopyFromPlayFab>d__36))]
	public override UniTask CopyFromPlayFab(NetworkContext playFabContext, NetworkContext nakamaContext, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	public override bool get_IsLoadingComplete() { }

	[CompilerGenerated]
	public bool get_IsProvideLocalData() { }

	public override IReadOnlyList<ILoadingTask> get_Tasks() { }

	[NullableContext(2)]
	public T GetData(string key) { }

	public bool HasData(string key) { }

	private void Loading() { }

	[AsyncStateMachine(typeof(<Loading>d__33))]
	public UniTask Loading(CancellationToken cancellationToken) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	private static ValueTuple<Dictionary`2<String, Collection>, String> ParseFromRemote(IEnumerable<String> collectionsIds, Dictionary<String, String> remoteData) { }

	[AsyncStateMachine(typeof(<PartialLoad>d__34))]
	public override UniTask PartialLoad(Dictionary<String, String> remoteData, CancellationToken token) { }

	[AsyncStateMachine(typeof(<PartialLoadProfile>d__37))]
	[NullableContext(0)]
	private UniTask<Boolean> PartialLoadProfile(Dictionary<String, String> partialRemoteData, CancellationToken token) { }

	[CompilerGenerated]
	private void set_IsLoadingComplete(bool value) { }

	[CompilerGenerated]
	public void set_IsProvideLocalData(bool value) { }

	public void SetData(string key, object data) { }

	public bool TaskComplete(string id) { }

}

