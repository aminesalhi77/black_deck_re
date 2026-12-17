using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureMainMenu : IFeature
{
	bool IsFirstOpenMainMenu { get; set; }

	UniTask OpenMainMenuWindow(CancellationToken token);

	IFeatureTutorialStage TryStartTutorial(bool trigger = true);

	void ExitToMainMenu();
}
