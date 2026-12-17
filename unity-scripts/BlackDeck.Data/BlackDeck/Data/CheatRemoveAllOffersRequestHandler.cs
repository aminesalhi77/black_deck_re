namespace BlackDeck.Data;

internal class CheatRemoveAllOffersRequestHandler : DataHandlerBase<CheatRemoveAllOffersRequest, CheatRemoveAllOffersResult>
{
	protected override bool HandleRequest(CheatRemoveAllOffersRequest request, IDataRequestContext context)
	{
		return false;
	}
}
