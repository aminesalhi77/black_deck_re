namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestLiveOpsStartedPopup : BaseRequest<DataRequestLiveOpsStartedPopup, DataResultLiveOpsStartedPopup>
{
	public string EventId; //Field offset: 0x48
	public DateTime PlayerTime; //Field offset: 0x50
	public DateTime UtcTime; //Field offset: 0x58
	public bool IsNeedAnnouncementLetter; //Field offset: 0x60

	public DataRequestLiveOpsStartedPopup() { }

}

