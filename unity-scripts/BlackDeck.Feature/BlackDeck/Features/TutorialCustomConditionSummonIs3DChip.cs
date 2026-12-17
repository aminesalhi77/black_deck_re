namespace BlackDeck.Features;

public class TutorialCustomConditionSummonIs3DChip : ITutorialCustomCondition
{
	public TutorialStepCustomCondition Type => TutorialStepCustomCondition.None;

	public bool CheckCondition()
	{
		return false;
	}
}
