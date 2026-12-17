namespace BlackDeck.Data;

internal class SellEquipmentsHandler : DataHandlerBase<SellEquipmentsRequest, DataSellEquipmentsRequestResult>
{
	protected override bool HandleRequest(SellEquipmentsRequest request, IDataRequestContext context)
	{
		return false;
	}
}
