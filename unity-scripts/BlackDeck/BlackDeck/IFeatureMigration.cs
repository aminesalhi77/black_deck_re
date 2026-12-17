using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureMigration : IFeature
{
	bool IsNeedMigrate { get; }

	UniTask Migration(NetworkContext contextFrom, NetworkContext contextTo, CancellationToken token);
}
