namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class RedeemGooglePlayInventoryItemsRequest : PlayFabRequestCommon
{
	public string CollectionId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public List<GooglePlayProductPurchase> Purchases; //Field offset: 0x30

	public RedeemGooglePlayInventoryItemsRequest() { }

}

