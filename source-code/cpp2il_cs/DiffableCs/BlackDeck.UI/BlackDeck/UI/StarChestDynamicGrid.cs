namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class StarChestDynamicGrid : DynamicGrid<StarChestMilestonePoint, IDataModelMission>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public StarChestDynamicGrid() { }

	protected virtual DynamicElement<StarChestMilestonePoint, IDataModelMission> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

