namespace BlackDeck.UI;

public class SummonDropRateGrid : DynamicGrid<SummonDropRateCardUI, SummonDropRateDynamicController>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<SummonDropRateCardUI, SummonDropRateDynamicController> CreateDynamicElement()
	{
		return null;
	}
}
