namespace BlackDeck.Data;

internal sealed class SetFavoriteCardRequestHandler : DataHandlerBase<SetFavoriteCardRequest, SetFavoriteCardRequestResult>
{
	private static bool Exists(IDataRequestContext context, string cardId)
	{
		return false;
	}

	protected override bool HandleRequest(SetFavoriteCardRequest request, IDataRequestContext context)
	{
		return false;
	}
}
