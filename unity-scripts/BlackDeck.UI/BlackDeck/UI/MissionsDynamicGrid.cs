namespace BlackDeck.UI;

public class MissionsDynamicGrid : DynamicGrid<MissionPanel, IDataModelMission>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<MissionPanel, IDataModelMission> CreateDynamicElement()
	{
		return null;
	}
}
