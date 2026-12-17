namespace BlackDeck.Features;

public class TutorialCustomConditionCardSkins : ITutorialCustomCondition
{
	public TutorialStepCustomCondition Type => TutorialStepCustomCondition.None;

	public bool CheckCondition()
	{
		return false;
	}
}
