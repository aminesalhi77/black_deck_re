namespace BlackDeck.Data;

internal class DataHandlerIAPClearPurchase : DataHandlerBase<DataRequestIAPClearPurchase, DataResultIAPClearPurchase>
{
	protected override bool HandleRequest(DataRequestIAPClearPurchase request, IDataRequestContext context)
	{
		return false;
	}
}
