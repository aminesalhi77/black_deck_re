namespace BlackDeck.UI;

public class SelectCardDynamicGrid : DynamicGrid<SelectCard, IDeckCard>
{
	public bool IsMaxLevelState { get; set; }

	public bool IsUseCardExpSlider { get; set; }

	protected override string ElementPoolTag => null;

	protected override DynamicElement<SelectCard, IDeckCard> CreateDynamicElement()
	{
		return null;
	}
}
