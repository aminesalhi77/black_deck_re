namespace BlackDeck.Data;

internal sealed class AddPurchaseRequestHandler : DataHandlerBase<AddPurchaseRequest, AddPurchaseRequestResult>
{
	protected override bool HandleRequest(AddPurchaseRequest request, IDataRequestContext context)
	{
		return false;
	}
}
