using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface ILoading
{
	IReadOnlyList<ILoadingTask> Tasks { get; }

	UniTask PartialLoad(Dictionary<string, string> remoteData, CancellationToken token);

	UniTask CopyFromPlayFab(NetworkContext playFabContext, NetworkContext nakamaContext, CancellationToken cancellationToken);
}
