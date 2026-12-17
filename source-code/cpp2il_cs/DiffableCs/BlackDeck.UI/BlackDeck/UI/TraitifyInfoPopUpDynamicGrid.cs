namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class TraitifyInfoPopUpDynamicGrid : DynamicGrid<TraitifyInfoLevelItem, TraitifyInfoPopUpDynamicController>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public TraitifyInfoPopUpDynamicGrid() { }

	protected virtual DynamicElement<TraitifyInfoLevelItem, TraitifyInfoPopUpDynamicController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

