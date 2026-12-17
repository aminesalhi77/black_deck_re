namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CheatAddOfferItemDynamicGrid : DynamicGrid<CheatAddOfferItem, IOfferConfig>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public CheatAddOfferItemDynamicGrid() { }

	protected virtual DynamicElement<CheatAddOfferItem, IOfferConfig> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

