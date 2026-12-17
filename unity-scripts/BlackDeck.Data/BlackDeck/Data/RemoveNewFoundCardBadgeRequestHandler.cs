namespace BlackDeck.Data;

internal class RemoveNewFoundCardBadgeRequestHandler : DataHandlerBase<RemoveNewFoundCardBadgeRequest, RemoveNewFoundCardRequestResult>
{
	protected override bool HandleRequest(RemoveNewFoundCardBadgeRequest request, IDataRequestContext context)
	{
		return false;
	}
}
