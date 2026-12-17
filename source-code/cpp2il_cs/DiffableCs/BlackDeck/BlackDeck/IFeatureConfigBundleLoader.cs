namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureConfigBundleLoader : IFeature
{

	public string AddressableBundlesUrl
	{
		 get { } //Length: 0
	}

	public string BundlePath
	{
		 get { } //Length: 0
	}

	public bool IsLoadFromCache
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public string StartBundleName
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public void ClearCache() { }

	public string get_AddressableBundlesUrl() { }

	public string get_BundlePath() { }

	public bool get_IsLoadFromCache() { }

	[NullableContext(2)]
	public string get_StartBundleName() { }

	[NullableContext(0)]
	public UniTask<Boolean> OnLoad(BundlesConfig config, int group, CancellationToken cancellationToken) { }

	public UniTask OnLoadFromCache(CancellationToken cancellationToken) { }

}

