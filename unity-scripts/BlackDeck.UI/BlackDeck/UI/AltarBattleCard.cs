using UnityEngine;

namespace BlackDeck.UI;

public class AltarBattleCard : GodBattleCard
{
	[SerializeField]
	private AltarCardState altarCardState;

	[SerializeField]
	private AbilityProgressPanel progressPanel;

	[SerializeField]
	private TutorialAltarItem tutorialItem;

	public override void Setup(IBattleCard card)
	{
	}

	public override void ResetElement()
	{
	}

	protected override void SetupImage(string cardID)
	{
	}

	public void SetIsAlly(bool isAlly)
	{
	}

	public void SetProgress(int counter, int totalCount)
	{
	}
}
