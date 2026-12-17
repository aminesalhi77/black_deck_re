namespace BlackDeck.Data;

internal class RemoveNewBadgeLettersRequestHandler : DataHandlerBase<RemoveNewBadgeLettersRequest, RemoveNewBadgeLettersRequestResult>
{
	protected override bool HandleRequest(RemoveNewBadgeLettersRequest request, IDataRequestContext context)
	{
		return false;
	}
}
