namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class MapDotStageDynamicGrid : DynamicGrid<MapDotStageUI, MapDotStage>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public MapDotStageDynamicGrid() { }

	protected virtual DynamicElement<MapDotStageUI, MapDotStage> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

