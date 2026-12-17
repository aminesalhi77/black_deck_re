namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class RedeemPlayStationStoreInventoryItemsRequest : PlayFabRequestCommon
{
	public string AuthorizationCode; //Field offset: 0x18
	public string CollectionId; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public EntityKey Entity; //Field offset: 0x30
	public string ServiceLabel; //Field offset: 0x38

	public RedeemPlayStationStoreInventoryItemsRequest() { }

}

