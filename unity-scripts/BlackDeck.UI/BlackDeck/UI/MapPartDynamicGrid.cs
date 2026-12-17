namespace BlackDeck.UI;

public class MapPartDynamicGrid : DynamicGrid<MapPartUI, int>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<MapPartUI, int> CreateDynamicElement()
	{
		return null;
	}
}
