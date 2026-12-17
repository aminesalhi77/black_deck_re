namespace BlackDeck.Data;

internal class PurchaseMarketSlotRequestHandler : DataHandlerBase<PurchaseMarketSlotRequest, PurchaseMarketSlotRequestResult>
{
	protected override bool HandleRequest(PurchaseMarketSlotRequest request, IDataRequestContext context)
	{
		return false;
	}

	private int GetFirstLockSlotId(IDataRequestContext context)
	{
		return 0;
	}
}
