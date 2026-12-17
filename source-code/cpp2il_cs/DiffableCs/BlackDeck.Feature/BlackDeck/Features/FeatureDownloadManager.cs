namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureDownloadManager : FeatureBase, IFeatureDownloadManager, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public string tag; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		[NullableContext(0)]
		internal bool <IsDownloadGroup>b__0(KeyValuePair<Int32, Queue`1<String>> pair) { }

	}

	[CompilerGenerated]
	private struct <DownloadCompleteGroup>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureDownloadManager <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string tag; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1, 1, 2, 1, 2, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"atlasses", "fontSprite", "font"})]
		private ValueTuple<IReadOnlyList`1<AssetReferenceT`1<SpriteAtlas>>, AssetReferenceT`1<TMP_SpriteAsset>, AssetReferenceT`1<TMP_FontAsset>> <references>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessQueue>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureDownloadManager <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private int <priority>5__2; //Field offset: 0x28
		[Nullable(0)]
		private string <tag>5__3; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartDownload>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureDownloadManager <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private string <language>5__2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<String> <dynamicTags>5__3; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<String> <>7__wrap3; //Field offset: 0x38
		[Nullable(0)]
		private string <tag>5__5; //Field offset: 0x50
		private Awaiter <>u__1; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<String> <>7__wrap5; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryDownloadWithRetries>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string tag; //Field offset: 0x20
		[Nullable(0)]
		public FeatureDownloadManager <>4__this; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		private int <maxRetries>5__2; //Field offset: 0x38
		private int <attempt>5__3; //Field offset: 0x3C
		private AsyncOperationHandle <handle>5__4; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForDownloadGroup>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureDownloadManager <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string tag; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string LocalTag = "LocalGraphics"; //Field offset: 0x0
	private const string SaveTimeKey = "SaveTime_"; //Field offset: 0x0
	private readonly SortedDictionary<Int32, Queue`1<String>> _queue; //Field offset: 0x10
	private readonly HashSet<String> _inProgress; //Field offset: 0x18
	private readonly List<AsyncOperationHandle> _asyncOperationHandles; //Field offset: 0x20
	private HashSet<String> _tags; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, String> _addressToLabels; //Field offset: 0x30
	private IFeatureConfigBundleLoader _featureConfigBundleLoader; //Field offset: 0x38
	private IConfigDownloadManager _downloadManagerConfig; //Field offset: 0x40
	private IConfig _config; //Field offset: 0x48
	private ILocalization _localization; //Field offset: 0x50
	private bool _isDontWait; //Field offset: 0x58
	[CompilerGenerated]
	private Action<String> OnDownloadComplete; //Field offset: 0x60

	public override event Action<String> OnDownloadComplete
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public FeatureDownloadManager() { }

	[CompilerGenerated]
	public override void add_OnDownloadComplete(Action<String> value) { }

	public override void BoostPriority(string tag) { }

	[AsyncStateMachine(typeof(<DownloadCompleteGroup>d__26))]
	private UniTask DownloadCompleteGroup(string tag, CancellationToken token) { }

	private void EditWebRequestURL(UnityWebRequest request) { }

	private void Enqueue(string tag, Nullable<Int32> priority = null) { }

	public override string GetTag(string spriteName) { }

	private void InitAddressToLabels() { }

	public override bool IsDownloadGroup(string tag) { }

	private bool IsNeedClear(string tag) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[AsyncStateMachine(typeof(<ProcessQueue>d__24))]
	private UniTask ProcessQueue(CancellationToken token) { }

	[CompilerGenerated]
	public override void remove_OnDownloadComplete(Action<String> value) { }

	[AsyncStateMachine(typeof(<StartDownload>d__17))]
	public UniTask StartDownload(CancellationToken token) { }

	[AsyncStateMachine(typeof(<TryDownloadWithRetries>d__25))]
	[NullableContext(0)]
	private UniTask<Boolean> TryDownloadWithRetries(string tag, CancellationToken token) { }

	[AsyncStateMachine(typeof(<WaitForDownloadGroup>d__27))]
	private UniTask WaitForDownloadGroup(string tag, CancellationToken token) { }

}

