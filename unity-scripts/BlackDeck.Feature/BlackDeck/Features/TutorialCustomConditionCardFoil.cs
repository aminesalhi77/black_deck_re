namespace BlackDeck.Features;

public class TutorialCustomConditionCardFoil : ITutorialCustomCondition
{
	public TutorialStepCustomCondition Type => TutorialStepCustomCondition.None;

	public bool CheckCondition()
	{
		return false;
	}
}
