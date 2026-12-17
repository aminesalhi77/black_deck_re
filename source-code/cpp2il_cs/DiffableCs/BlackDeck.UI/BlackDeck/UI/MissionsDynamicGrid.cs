namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class MissionsDynamicGrid : DynamicGrid<MissionPanel, IDataModelMission>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public MissionsDynamicGrid() { }

	protected virtual DynamicElement<MissionPanel, IDataModelMission> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

