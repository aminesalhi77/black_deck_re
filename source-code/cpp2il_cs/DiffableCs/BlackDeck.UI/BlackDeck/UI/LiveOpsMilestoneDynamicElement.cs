namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class LiveOpsMilestoneDynamicElement : DynamicElement<LiveOpsMilestonePoint, IDataModelMission>
{
	private string _liveOpsPointsIconId; //Field offset: 0x40

	public LiveOpsMilestoneDynamicElement() { }

	protected virtual void OnResetView(LiveOpsMilestonePoint view) { }

	protected virtual void OnSetupView(LiveOpsMilestonePoint view) { }

	public void SetLiveOpsPointsIconId(string liveOpsPointsIconId) { }

}

