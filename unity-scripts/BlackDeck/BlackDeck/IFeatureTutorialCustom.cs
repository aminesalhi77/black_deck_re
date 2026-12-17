namespace BlackDeck;

public interface IFeatureTutorialCustom : IFeature
{
	bool CheckCondition(TutorialStepCustomCondition condition);

	void StartStep(IConfigTutorialCustomLogic? logicConfig);

	void CompleteStep(IConfigTutorialCustomLogic? logicConfig);
}
