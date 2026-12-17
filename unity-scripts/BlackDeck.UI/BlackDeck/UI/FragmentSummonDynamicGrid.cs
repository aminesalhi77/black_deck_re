namespace BlackDeck.UI;

public class FragmentSummonDynamicGrid : DynamicGrid<FragmentSummonCardsGridPanel, FragmentSummonDynamicGridController>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<FragmentSummonCardsGridPanel, FragmentSummonDynamicGridController> CreateDynamicElement()
	{
		return null;
	}
}
