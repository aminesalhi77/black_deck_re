namespace BlackDeck.Features;

public class TutorialCustomConditionCardClassesUnlock : ITutorialCustomCondition
{
	public TutorialStepCustomCondition Type => TutorialStepCustomCondition.None;

	public bool CheckCondition()
	{
		return false;
	}
}
