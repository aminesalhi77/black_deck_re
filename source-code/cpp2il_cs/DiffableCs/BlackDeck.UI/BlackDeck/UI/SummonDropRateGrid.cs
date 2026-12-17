namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class SummonDropRateGrid : DynamicGrid<SummonDropRateCardUI, SummonDropRateDynamicController>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public SummonDropRateGrid() { }

	protected virtual DynamicElement<SummonDropRateCardUI, SummonDropRateDynamicController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

