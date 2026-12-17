using System;

namespace BlackDeck;

public class DataRequestLiveOpsStartedPopup : BaseRequest<DataRequestLiveOpsStartedPopup, DataResultLiveOpsStartedPopup>
{
	public string EventId;

	public DateTime PlayerTime;

	public DateTime UtcTime;

	public bool IsNeedAnnouncementLetter;
}
