namespace BlackDeck.Data;

internal class DataHandlerLiveOpsStartedPopup : DataHandlerBase<DataRequestLiveOpsStartedPopup, DataResultLiveOpsStartedPopup>
{
	protected override bool HandleRequest(DataRequestLiveOpsStartedPopup request, IDataRequestContext context)
	{
		return false;
	}
}
