namespace BlackDeck.UI;

public class MapDotDynamicGrid : DynamicGrid<MapDotUI, MapDot>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<MapDotUI, MapDot> CreateDynamicElement()
	{
		return null;
	}
}
