namespace BlackDeck.UI;

public class LiveOpsDynamicGrid : DynamicGrid<LiveOpsMilestonePoint, IDataModelMission>
{
	private string _liveOpsPointsIconId;

	protected override string ElementPoolTag => null;

	protected override DynamicElement<LiveOpsMilestonePoint, IDataModelMission> CreateDynamicElement()
	{
		return null;
	}

	public void SetLiveOpsPointsIconId(string iconId)
	{
	}
}
