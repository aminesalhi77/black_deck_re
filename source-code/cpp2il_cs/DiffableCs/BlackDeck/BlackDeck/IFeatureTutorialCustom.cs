namespace BlackDeck;

[NullableContext(2)]
public interface IFeatureTutorialCustom : IFeature
{

	public bool CheckCondition(TutorialStepCustomCondition condition) { }

	public void CompleteStep(IConfigTutorialCustomLogic logicConfig) { }

	public void StartStep(IConfigTutorialCustomLogic logicConfig) { }

}

