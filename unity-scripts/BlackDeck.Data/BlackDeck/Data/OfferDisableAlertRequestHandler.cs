namespace BlackDeck.Data;

internal class OfferDisableAlertRequestHandler : DataHandlerBase<OfferDisableAlertRequest, OfferDisableAlertRequestResult>
{
	protected override bool HandleRequest(OfferDisableAlertRequest request, IDataRequestContext context)
	{
		return false;
	}
}
