namespace BlackDeck.UI;

public class FoilCardInfoPopUpDynamicGrid : DynamicGrid<FoilCardInfoLevelItem, FoilCardInfoPopUpDynamicController>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<FoilCardInfoLevelItem, FoilCardInfoPopUpDynamicController> CreateDynamicElement()
	{
		return null;
	}
}
