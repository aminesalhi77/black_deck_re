namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class GrowthFundDynamicGrid : DynamicGrid<GrowthFundItem, GrowthFundItemController>
{
	private string _itemPoolTag; //Field offset: 0x178

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 8
	}

	public GrowthFundDynamicGrid() { }

	protected virtual DynamicElement<GrowthFundItem, GrowthFundItemController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

	public void Setup(IEnumerable<GrowthFundItemController> controllers, int maxVisibleCount, string itemPoolTag) { }

}

