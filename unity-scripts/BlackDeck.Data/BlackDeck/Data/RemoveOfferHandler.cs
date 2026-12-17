namespace BlackDeck.Data;

internal sealed class RemoveOfferHandler : DataHandlerBase<RemoveOfferRequest, RemoveOfferResult>
{
	protected override bool HandleRequest(RemoveOfferRequest request, IDataRequestContext context)
	{
		return false;
	}
}
