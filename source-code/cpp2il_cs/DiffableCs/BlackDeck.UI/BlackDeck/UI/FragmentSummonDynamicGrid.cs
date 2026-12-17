namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class FragmentSummonDynamicGrid : DynamicGrid<FragmentSummonCardsGridPanel, FragmentSummonDynamicGridController>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public FragmentSummonDynamicGrid() { }

	protected virtual DynamicElement<FragmentSummonCardsGridPanel, FragmentSummonDynamicGridController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

