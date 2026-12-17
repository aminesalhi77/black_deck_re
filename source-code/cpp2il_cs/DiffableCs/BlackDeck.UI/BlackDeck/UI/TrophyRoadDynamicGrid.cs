namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class TrophyRoadDynamicGrid : DynamicGrid<TrophyRoadLevelPanel, TrophyRoadDynamicGridController>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public TrophyRoadDynamicGrid() { }

	protected virtual DynamicElement<TrophyRoadLevelPanel, TrophyRoadDynamicGridController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

