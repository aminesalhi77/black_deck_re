namespace BlackDeck.Features;

public class TutorialCustomConditionPromoteGod : ITutorialCustomCondition
{
	public TutorialStepCustomCondition Type => TutorialStepCustomCondition.None;

	public bool CheckCondition()
	{
		return false;
	}
}
