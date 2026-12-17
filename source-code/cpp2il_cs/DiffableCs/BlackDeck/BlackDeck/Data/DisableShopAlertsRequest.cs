namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DisableShopAlertsRequest : BaseRequest<DisableShopAlertsRequest, DisableShopAlertsRequestResult>
{
	public string ShopId; //Field offset: 0x48
	public ShopTabs TabPackId; //Field offset: 0x50

	[JsonConstructor]
	public DisableShopAlertsRequest() { }

	public DisableShopAlertsRequest(string shopId, ShopTabs tabPackId) { }

}

