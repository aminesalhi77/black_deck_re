namespace BlackDeck.UI;

public class CheatCardDynamicElement : CardDynamicElement
{
	public CheatCardDynamicElement(bool isUnitTypeState, IDeckCard upgradeDeckCard)
		: base(isUnitTypeState: false, null)
	{
	}

	protected override void OnSetupView(CardUI cardUi)
	{
	}
}
