namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class LiveOpsDynamicGrid : DynamicGrid<LiveOpsMilestonePoint, IDataModelMission>
{
	private string _liveOpsPointsIconId; //Field offset: 0x178

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public LiveOpsDynamicGrid() { }

	protected virtual DynamicElement<LiveOpsMilestonePoint, IDataModelMission> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

	public void SetLiveOpsPointsIconId(string iconId) { }

}

