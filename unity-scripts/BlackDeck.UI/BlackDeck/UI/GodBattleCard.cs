using UnityEngine;

namespace BlackDeck.UI;

public class GodBattleCard : BattleCardUI
{
	[SerializeField]
	private GodCardState godCardState;

	protected override void SetupImage(string cardID)
	{
	}

	public override void ResetElement()
	{
	}
}
