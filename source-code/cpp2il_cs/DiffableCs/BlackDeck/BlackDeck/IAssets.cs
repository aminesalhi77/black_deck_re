namespace BlackDeck;

[NullableContext(1)]
public interface IAssets : IModule
{

	public event Action<String> OnDownloadComplete
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IConfigDownloadManager DownloadManager
	{
		 get { } //Length: 0
	}

	public Sprite ErrorSprite
	{
		 get { } //Length: 0
	}

	public bool RemoteAssetsEnable
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnDownloadComplete(Action<String> value) { }

	public void Clear() { }

	public IPoolElement Get(string poolTag, Transform parent) { }

	public T Get(string poolTag, Transform parent, Vector3 localPosition, Quaternion quaternion) { }

	public IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition, Quaternion quaternion) { }

	public T Get(string poolTag, Transform parent, Vector3 localPosition, Vector3 localScale) { }

	public IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition, Vector3 localScale) { }

	public T Get(string poolTag, Transform parent, Vector3 localPosition) { }

	public IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition) { }

	public T Get(string poolTag, Transform parent) { }

	public IPoolElement Get(string poolTag, Vector3 position) { }

	public T Get(string poolTag) { }

	public IPoolElement Get(string poolTag) { }

	public T Get(string poolTag, Vector3 position) { }

	public IConfigDownloadManager get_DownloadManager() { }

	public Sprite get_ErrorSprite() { }

	public bool get_RemoteAssetsEnable() { }

	public IEnumerable<T> GetAllActiveElements() { }

	public string GetAvatar(int index) { }

	public string GetAvatar(string index) { }

	public Material GetMaterials(MaterialType type) { }

	public Sprite GetSprite(string spriteName) { }

	public T GetStatic(string poolTag) { }

	public UniTask InitPoolElementsAsync(CancellationToken token) { }

	public UniTask InitRemoteAtlases(IReadOnlyList<AssetReferenceT`1<SpriteAtlas>> atlases, CancellationToken token) { }

	public UniTask InstantiatePoolElementsAsync(CancellationToken token) { }

	public UniTask<Sprite> LoadResource(string path) { }

	public void Release(IPoolElement poolElement) { }

	public void Release(ValueTuple<IPoolElement, IPoolElement> poolElement) { }

	public void Release(IList<T> list, bool isClearList = true) { }

	[CompilerGenerated]
	public void remove_OnDownloadComplete(Action<String> value) { }

	public void set_RemoteAssetsEnable(bool value) { }

	public ValueTuple<T, TF> TryGet(string poolTag, Transform parent) { }

	public ValueTuple<T, TF> TryGet(string poolTag, Transform parent, Vector3 localPosition) { }

	public void UnloadResource(string path) { }

}

