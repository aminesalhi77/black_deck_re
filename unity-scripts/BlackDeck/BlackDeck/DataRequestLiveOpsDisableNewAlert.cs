namespace BlackDeck;

public class DataRequestLiveOpsDisableNewAlert : BaseRequest<DataRequestLiveOpsDisableNewAlert, DataResultLiveOpsDisableNewAlert>
{
	public string EventId;

	public bool IsAnnounced;
}
