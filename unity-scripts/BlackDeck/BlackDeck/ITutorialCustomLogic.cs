namespace BlackDeck;

public interface ITutorialCustomLogic
{
	void StartStep(IConfigTutorialCustomLogic config);

	void CompleteStep(IConfigTutorialCustomLogic config);
}
