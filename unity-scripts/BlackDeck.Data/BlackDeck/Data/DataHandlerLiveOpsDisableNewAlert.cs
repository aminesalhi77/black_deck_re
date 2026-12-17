namespace BlackDeck.Data;

internal class DataHandlerLiveOpsDisableNewAlert : DataHandlerBase<DataRequestLiveOpsDisableNewAlert, DataResultLiveOpsDisableNewAlert>
{
	protected override bool HandleRequest(DataRequestLiveOpsDisableNewAlert request, IDataRequestContext context)
	{
		return false;
	}
}
