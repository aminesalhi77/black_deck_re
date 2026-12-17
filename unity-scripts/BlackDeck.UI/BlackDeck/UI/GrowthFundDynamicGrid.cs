using System.Collections.Generic;

namespace BlackDeck.UI;

public class GrowthFundDynamicGrid : DynamicGrid<GrowthFundItem, GrowthFundItemController>
{
	private string _itemPoolTag;

	protected override string ElementPoolTag => null;

	public void Setup(IEnumerable<GrowthFundItemController> controllers, int maxVisibleCount, string itemPoolTag)
	{
	}

	protected override DynamicElement<GrowthFundItem, GrowthFundItemController> CreateDynamicElement()
	{
		return null;
	}
}
