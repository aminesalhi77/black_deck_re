namespace BlackDeck.UI;

public class TraitifyInfoPopUpDynamicGrid : DynamicGrid<TraitifyInfoLevelItem, TraitifyInfoPopUpDynamicController>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<TraitifyInfoLevelItem, TraitifyInfoPopUpDynamicController> CreateDynamicElement()
	{
		return null;
	}
}
