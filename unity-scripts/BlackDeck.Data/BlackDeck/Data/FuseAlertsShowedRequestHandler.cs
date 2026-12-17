namespace BlackDeck.Data;

internal class FuseAlertsShowedRequestHandler : DataHandlerBase<FuseAlertsShowedRequest, FuseAlertsShowedRequestResult>
{
	protected override bool HandleRequest(FuseAlertsShowedRequest request, IDataRequestContext context)
	{
		return false;
	}
}
