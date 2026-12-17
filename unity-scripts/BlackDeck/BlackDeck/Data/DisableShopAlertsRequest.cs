using Newtonsoft.Json;

namespace BlackDeck.Data;

public class DisableShopAlertsRequest : BaseRequest<DisableShopAlertsRequest, DisableShopAlertsRequestResult>
{
	public string ShopId;

	public ConfigEnums.ShopTabs TabPackId;

	[JsonConstructor]
	public DisableShopAlertsRequest()
	{
	}

	public DisableShopAlertsRequest(string shopId, ConfigEnums.ShopTabs tabPackId)
	{
	}
}
