namespace BlackDeck.UI;

public class CheatAddOfferItemDynamicElement : DynamicElement<CheatAddOfferItem, IOfferConfig>
{
	private bool _isSelected;

	public bool IsSelected => false;

	protected override void OnSetupView(CheatAddOfferItem view)
	{
	}

	protected override void OnResetView(CheatAddOfferItem view)
	{
	}
}
