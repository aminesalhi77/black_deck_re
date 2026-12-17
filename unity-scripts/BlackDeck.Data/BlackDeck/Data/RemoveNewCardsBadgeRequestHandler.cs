namespace BlackDeck.Data;

internal class RemoveNewCardsBadgeRequestHandler : DataHandlerBase<RemoveNewCardsBadgeRequest, RemoveNewCardsRequestResult>
{
	protected override bool HandleRequest(RemoveNewCardsBadgeRequest request, IDataRequestContext context)
	{
		return false;
	}
}
