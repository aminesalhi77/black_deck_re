namespace BlackDeck.Data;

internal class DataHandlerIAPAddPurchase : DataHandlerBase<DataRequestIAPAddPurchase, DataResultIAPAddPurchase>
{
	protected override bool HandleRequest(DataRequestIAPAddPurchase request, IDataRequestContext context)
	{
		return false;
	}
}
