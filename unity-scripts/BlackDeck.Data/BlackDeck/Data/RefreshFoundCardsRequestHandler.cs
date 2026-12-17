namespace BlackDeck.Data;

internal class RefreshFoundCardsRequestHandler : DataHandlerBase<RefreshFoundCardsRequest, RefreshFoundCardsRequestResult>
{
	protected override bool HandleRequest(RefreshFoundCardsRequest request, IDataRequestContext context)
	{
		return false;
	}
}
