namespace BlackDeck.Data;

internal class DisableShopAlertsRequestHandler : DataHandlerBase<DisableShopAlertsRequest, DisableShopAlertsRequestResult>
{
	protected override bool HandleRequest(DisableShopAlertsRequest request, IDataRequestContext context)
	{
		return false;
	}
}
