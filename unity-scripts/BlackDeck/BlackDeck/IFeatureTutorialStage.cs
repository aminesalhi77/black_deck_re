using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureTutorialStage
{
	IConfigTutorialStage Config { get; }

	IFeatureTutorialStep StepActive { get; }

	bool IsComplete { get; }

	bool IsRunning { get; }

	bool IsStarted { get; }

	void Complete();

	void Reset();

	UniTask Wait(CancellationToken token);
}
