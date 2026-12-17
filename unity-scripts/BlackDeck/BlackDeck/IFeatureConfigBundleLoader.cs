using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureConfigBundleLoader : IFeature
{
	string? StartBundleName { get; }

	string AddressableBundlesUrl { get; }

	string BundlePath { get; }

	bool IsLoadFromCache { get; }

	UniTask OnLoadFromCache(CancellationToken cancellationToken);

	void ClearCache();

	UniTask<bool> OnLoad(BundlesConfig config, int group, CancellationToken cancellationToken);
}
