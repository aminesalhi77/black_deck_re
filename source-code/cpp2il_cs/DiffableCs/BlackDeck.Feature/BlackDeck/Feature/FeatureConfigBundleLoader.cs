namespace BlackDeck.Feature;

[Nullable(0)]
[NullableContext(1)]
public class FeatureConfigBundleLoader : FeatureBase, IFeatureConfigBundleLoader, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		[Nullable(0)]
		public AssetBundle unloadBundle; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		[NullableContext(0)]
		internal bool <DownloadOrLoadFromCacheBundles>b__0(KeyValuePair<String, AssetBundle> pair) { }

	}

	[CompilerGenerated]
	private struct <DownloadOrLoadFromCacheBundles>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<AssetBundle> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Bundle bundleInfo; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private string <bundleName>5__2; //Field offset: 0x30
		private CachedAssetBundle <cachedAssetBundle>5__3; //Field offset: 0x38
		private int <count>5__4; //Field offset: 0x50
		[Nullable(0)]
		private string <url>5__5; //Field offset: 0x58
		[Nullable(0)]
		private Exception <exception>5__6; //Field offset: 0x60
		private float <time>5__7; //Field offset: 0x68
		private Awaiter <>u__1; //Field offset: 0x70
		[Nullable(0)]
		private object <>7__wrap7; //Field offset: 0x80
		private int <>7__wrap8; //Field offset: 0x88
		[Nullable(0)]
		private UnityWebRequest <request>5__10; //Field offset: 0x90
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<UnityWebRequest> <>u__2; //Field offset: 0x98
		[Nullable(0)]
		private KeyValuePair<String, AssetBundle> <cachedBundlesByUrlPair>5__11; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnLoad>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BundlesConfig config; //Field offset: 0x20
		public int group; //Field offset: 0x28
		[Nullable(0)]
		public FeatureConfigBundleLoader <>4__this; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		[Nullable(0)]
		private object <globalConfig>5__2; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<AssetBundle> <>u__2; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<Object> <>u__3; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnLoadFromCache>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureConfigBundleLoader <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28
		[Nullable(0)]
		private object <globalConfig>5__2; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<AssetBundle> <>u__2; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<Object> <>u__3; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	private static ILogger _logger; //Field offset: 0x0
	private const string _KEY_PREVIOUS_BUNDLES = "previous_bundes"; //Field offset: 0x0
	private const string _KEY_PREVIOUS_GROUP = "previous_group"; //Field offset: 0x0
	private static readonly HashSet<String> CachedStarted; //Field offset: 0x8
	private static readonly Dictionary<String, AssetBundle> CachedBundlesByUrl; //Field offset: 0x10
	private static readonly Dictionary<String, AssetBundle> CachedBundlesByDistributor; //Field offset: 0x18
	[Nullable(2)]
	private Bundle _loadBundleInfo; //Field offset: 0x10
	[Nullable(2)]
	private Bundle _realBundleInfo; //Field offset: 0x18
	[Nullable(2)]
	private AssetBundle _bundle; //Field offset: 0x20
	private bool _isLoad; //Field offset: 0x28
	[CompilerGenerated]
	private string <BundlePath>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <AddressableBundlesUrl>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsLoadFromCache>k__BackingField; //Field offset: 0x40

	public private override string AddressableBundlesUrl
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override string BundlePath
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override bool IsLoadFromCache
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override string StartBundleName
	{
		 get { } //Length: 92
	}

	private static FeatureConfigBundleLoader() { }

	public FeatureConfigBundleLoader() { }

	public override void ClearCache() { }

	[AsyncStateMachine(typeof(<DownloadOrLoadFromCacheBundles>d__27))]
	private static UniTask<AssetBundle> DownloadOrLoadFromCacheBundles(Bundle bundleInfo, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	public override string get_AddressableBundlesUrl() { }

	[CompilerGenerated]
	public override string get_BundlePath() { }

	[CompilerGenerated]
	public override bool get_IsLoadFromCache() { }

	public override string get_StartBundleName() { }

	private string GetAddressableUrl(string bundleName) { }

	private bool IsLoad() { }

	[AsyncStateMachine(typeof(<OnLoad>d__26))]
	[NullableContext(0)]
	public override UniTask<Boolean> OnLoad(BundlesConfig config, int group, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<OnLoadFromCache>d__24))]
	public override UniTask OnLoadFromCache(CancellationToken cancellationToken) { }

	[CompilerGenerated]
	private void set_AddressableBundlesUrl(string value) { }

	[CompilerGenerated]
	private void set_BundlePath(string value) { }

	[CompilerGenerated]
	private void set_IsLoadFromCache(bool value) { }

}

