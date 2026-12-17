namespace BlackDeck.Data;

internal sealed class AddOfferHandler : DataHandlerBase<AddOfferRequest, AddOfferResult>
{
	protected override bool HandleRequest(AddOfferRequest request, IDataRequestContext context)
	{
		return false;
	}
}
