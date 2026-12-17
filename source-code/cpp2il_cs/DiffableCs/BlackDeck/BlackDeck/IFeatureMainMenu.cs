namespace BlackDeck;

public interface IFeatureMainMenu : IFeature
{

	public bool IsFirstOpenMainMenu
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void ExitToMainMenu() { }

	public bool get_IsFirstOpenMainMenu() { }

	public UniTask OpenMainMenuWindow(CancellationToken token) { }

	public void set_IsFirstOpenMainMenu(bool value) { }

	[NullableContext(1)]
	public IFeatureTutorialStage TryStartTutorial(bool trigger = true) { }

}

