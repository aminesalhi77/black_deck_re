namespace BlackDeck.Features;

public class TutorialCustomConditionDungeonFactionsAvailable : ITutorialCustomCondition
{
	public TutorialStepCustomCondition Type => TutorialStepCustomCondition.None;

	public bool CheckCondition()
	{
		return false;
	}
}
