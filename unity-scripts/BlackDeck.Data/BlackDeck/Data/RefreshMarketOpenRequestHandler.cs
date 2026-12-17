namespace BlackDeck.Data;

internal class RefreshMarketOpenRequestHandler : DataHandlerBase<RefreshMarketOpenRequest, RefreshMarketRequestResult>
{
	protected override bool HandleRequest(RefreshMarketOpenRequest request, IDataRequestContext context)
	{
		return false;
	}
}
