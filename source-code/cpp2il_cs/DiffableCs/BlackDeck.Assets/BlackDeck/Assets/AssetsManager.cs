namespace BlackDeck.Assets;

[Nullable(0)]
[NullableContext(1)]
internal class AssetsManager : MonoBehaviour, IAssets, IModule, IModuleInitialize
{
	[CompilerGenerated]
	private sealed class <GetAllActiveElements>d__65 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		private T <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		[Nullable(0)]
		public AssetsManager <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<IPoolElement> <>7__wrap1; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 160
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 164
		}

		[DebuggerHidden]
		public <GetAllActiveElements>d__65`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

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
	private struct <InitPoolElementsAsync>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AssetsManager <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private IPoolElement <element>5__2; //Field offset: 0x28
		private int <index>5__3; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InstantiatePoolElementsAsync>d__43 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AssetsManager <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InstantiatePoolGroupAsync>d__42 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		public LoadGroup group; //Field offset: 0x20
		[Nullable(0)]
		public AssetsManager <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		private List<AsyncOperationHandle`1<GameObject>> <asyncOperationHandlers>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38
		private int <i>5__3; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private AsyncOperationHandle<GameObject> <handler>5__4; //Field offset: 0x50
		[Nullable(0)]
		private PoolConfig <config>5__5; //Field offset: 0x68
		private int <j>5__6; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadRemoteAtlas>d__84 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public AssetReferenceT<SpriteAtlas> remoteAtlas; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public AssetsManager <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private AsyncOperationHandle<SpriteAtlas> <loadAtlasAsync>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadResource>d__72 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Sprite> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string path; //Field offset: 0x20
		[Nullable(0)]
		public AssetsManager <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<Object> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static bool _remoteAssetsEnable; //Field offset: 0x0
	private const string PoolTagsScriptPath = "Assets/_GameAssets_/Scripts/_Assets/Pool/PoolTags.cs"; //Field offset: 0x0
	private const string DynamicPoolPath = "Assets/_GameAssets_/Configurations/Pool/Dynamic"; //Field offset: 0x0
	private const string StaticPoolPath = "Assets/_GameAssets_/Configurations/Pool/Static"; //Field offset: 0x0
	private const string LocalPoolPath = "Assets/_GameAssets_/Configurations/Pool/Local"; //Field offset: 0x0
	private const string PoolPath = "Assets/_GameAssets_/Configurations/Pool"; //Field offset: 0x0
	private const string BuildInPoolConfigTag = "build_in_pool_config"; //Field offset: 0x0
	private const string RemotePoolConfigKey = "RemoteDynamicPoolConfig"; //Field offset: 0x0
	private static Dictionary<String, PoolConfig> _configs; //Field offset: 0x8
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 1})]
	private static readonly Dictionary<String, UniTask`1<Object>> IsLoadedAssets; //Field offset: 0x10
	[Header("Atlases")]
	[SerializeField]
	private List<SpriteAtlas> spriteAtlases; //Field offset: 0x20
	[SerializeField]
	private Sprite errorSprite; //Field offset: 0x28
	[Header("Materials")]
	[SerializeField]
	private List<Material> gameMaterials; //Field offset: 0x30
	[Header("DownloadManager")]
	[SerializeField]
	private ConfigDownloadManager downloadManager; //Field offset: 0x38
	private IFeatureDownloadManager _featureDownloadManager; //Field offset: 0x40
	[SerializeField]
	private Transform poolRoot; //Field offset: 0x48
	[SerializeField]
	private bool createNewRootForBigPools; //Field offset: 0x50
	private readonly Dictionary<String, HashSet`1<IPoolElement>> _pool; //Field offset: 0x58
	private readonly Dictionary<String, MonoBehaviour> _poolPrefabs; //Field offset: 0x60
	private readonly Dictionary<String, Transform> _poolParents; //Field offset: 0x68
	private readonly Dictionary<String, Int32> _createCounters; //Field offset: 0x70
	private readonly List<IPoolElement> _localCache; //Field offset: 0x78
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	private readonly List<AsyncOperationHandle`1<GameObject>> _objectHandles; //Field offset: 0x80
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private AsyncOperationHandle<RemoteDynamicPoolConfig> _remoteConfigHandle; //Field offset: 0x88
	private RemoteDynamicPoolConfig _remoteDynamicPoolConfig; //Field offset: 0xA0
	private readonly Dictionary<String, ResourceData> _cachedResourceByPath; //Field offset: 0xA8
	[CompilerGenerated]
	private Action<String> OnDownloadComplete; //Field offset: 0xB0
	private readonly Dictionary<String, SpriteAtlas> _spriteAtlasByNameSprite; //Field offset: 0xB8
	private readonly Dictionary<String, Sprite> _spriteByName; //Field offset: 0xC0
	private readonly Dictionary<String, Sprite> _addressableSprites; //Field offset: 0xC8
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 1})]
	private readonly Dictionary<String, AsyncOperationHandle`1<Sprite>> _asyncOperationHandles; //Field offset: 0xD0

	public override event Action<String> OnDownloadComplete
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override IConfigDownloadManager DownloadManager
	{
		 get { } //Length: 8
	}

	public override Sprite ErrorSprite
	{
		 get { } //Length: 8
	}

	public override int Order
	{
		 get { } //Length: 8
	}

	public override bool RemoteAssetsEnable
	{
		 get { } //Length: 88
		 set { } //Length: 96
	}

	private static AssetsManager() { }

	public AssetsManager() { }

	[CompilerGenerated]
	public override void add_OnDownloadComplete(Action<String> value) { }

	private void Awake() { }

	public override void Clear() { }

	private void ClearAsyncOperation() { }

	public override T Get(string poolTag, Transform parent, Vector3 localPosition, Quaternion quaternion) { }

	public override IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition, Quaternion quaternion) { }

	public override T Get(string poolTag, Transform parent, Vector3 localPosition, Vector3 localScale) { }

	public override T Get(string poolTag) { }

	public override T Get(string poolTag, Transform parent, Vector3 localPosition) { }

	public override IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition) { }

	public override T Get(string poolTag, Transform parent) { }

	public override IPoolElement Get(string poolTag, Transform parent) { }

	public override T Get(string poolTag, Vector3 position) { }

	public override IPoolElement Get(string poolTag, Vector3 position) { }

	public override IPoolElement Get(string poolTag) { }

	public override IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition, Vector3 localScale) { }

	public override IConfigDownloadManager get_DownloadManager() { }

	public override Sprite get_ErrorSprite() { }

	public override int get_Order() { }

	public override bool get_RemoteAssetsEnable() { }

	[IteratorStateMachine(typeof(<GetAllActiveElements>d__65`1))]
	public override IEnumerable<T> GetAllActiveElements() { }

	public override string GetAvatar(string index) { }

	public override string GetAvatar(int index) { }

	public override Material GetMaterials(MaterialType type) { }

	private Transform GetOrCreatePoolParent(string poolTag) { }

	public override Sprite GetSprite(string spriteName) { }

	private IResourceLocation GetSpriteLocation(string spriteName) { }

	public static string GetSpriteName(Sprite sprite) { }

	public override T GetStatic(string poolTag) { }

	private void InitializeConfigs() { }

	private void InitializeSpriteAtlas() { }

	[AsyncStateMachine(typeof(<InitPoolElementsAsync>d__45))]
	public override UniTask InitPoolElementsAsync(CancellationToken token) { }

	public override UniTask InitRemoteAtlases(IReadOnlyList<AssetReferenceT`1<SpriteAtlas>> atlases, CancellationToken token) { }

	[AsyncStateMachine(typeof(<InstantiatePoolElementsAsync>d__43))]
	public override UniTask InstantiatePoolElementsAsync(CancellationToken token) { }

	[AsyncStateMachine(typeof(<InstantiatePoolGroupAsync>d__42))]
	public UniTask InstantiatePoolGroupAsync(CancellationToken token, LoadGroup group) { }

	private bool IsAllComplete(IEnumerable<AsyncOperationHandle`1<GameObject>> asyncOperationHandlers) { }

	[AsyncStateMachine(typeof(<LoadRemoteAtlas>d__84))]
	private UniTask LoadRemoteAtlas(AssetReferenceT<SpriteAtlas> remoteAtlas, CancellationToken token) { }

	[AsyncStateMachine(typeof(<LoadResource>d__72))]
	public override UniTask<Sprite> LoadResource(string path) { }

	public void OnDestroy() { }

	public override void OnInitialize() { }

	public override void Release(IPoolElement poolElement) { }

	public override void Release(IList<T> list, bool isClearList = true) { }

	public override void Release(ValueTuple<IPoolElement, IPoolElement> poolElement) { }

	[CompilerGenerated]
	public override void remove_OnDownloadComplete(Action<String> value) { }

	public override void set_RemoteAssetsEnable(bool value) { }

	private bool TryCreate(string poolTag, out IPoolElement instance) { }

	private bool TryCreatePoolElement(string poolTag, out IPoolElement poolElement) { }

	public override ValueTuple<T, TF> TryGet(string poolTag, Transform parent, Vector3 localPosition) { }

	public override ValueTuple<T, TF> TryGet(string poolTag, Transform parent) { }

	private bool TryGetLocalSpriteMock(string key, out Sprite sprite) { }

	private bool TryGetPool(string poolTag, out HashSet<IPoolElement>& poolSet) { }

	private bool TryGetPoolConfig(string poolTag, out PoolConfig config) { }

	private bool TryLoadAddressableSprite(string spriteName, out Sprite sprite) { }

	private bool TrySpriteFromAddressable(string spriteName, out Sprite sprite) { }

	public override void UnloadResource(string path) { }

}

