namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class FoilCardInfoPopUpDynamicGrid : DynamicGrid<FoilCardInfoLevelItem, FoilCardInfoPopUpDynamicController>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public FoilCardInfoPopUpDynamicGrid() { }

	protected virtual DynamicElement<FoilCardInfoLevelItem, FoilCardInfoPopUpDynamicController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

