using System;

namespace BlackDeck;

public class DataRequestLiveOpsRefresh : BaseRequest<DataRequestLiveOpsRefresh, DataResultLiveOpsRefresh>
{
	public DateTime Time;
}
