namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ConsumePS5EntitlementsRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public PlayStation5Payload MarketplaceSpecificData; //Field offset: 0x28

	public ConsumePS5EntitlementsRequest() { }

}

