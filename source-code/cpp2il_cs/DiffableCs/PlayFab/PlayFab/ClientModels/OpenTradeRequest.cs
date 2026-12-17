namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class OpenTradeRequest : PlayFabRequestCommon
{
	public List<String> AllowedPlayerIds; //Field offset: 0x18
	public List<String> OfferedInventoryInstanceIds; //Field offset: 0x20
	public List<String> RequestedCatalogItemIds; //Field offset: 0x28

	public OpenTradeRequest() { }

}

