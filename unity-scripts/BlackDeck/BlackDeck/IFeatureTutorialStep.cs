using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureTutorialStep
{
	IConfigTutorialStep Config { get; }

	bool IsRunning { get; }

	bool IsComplete { get; }

	UniTask Wait(CancellationToken token);
}
