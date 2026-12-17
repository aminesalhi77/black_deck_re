namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class RedeemNintendoEShopInventoryItemsRequest : PlayFabRequestCommon
{
	public string CollectionId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public string NintendoServiceAccountIdToken; //Field offset: 0x30

	public RedeemNintendoEShopInventoryItemsRequest() { }

}

