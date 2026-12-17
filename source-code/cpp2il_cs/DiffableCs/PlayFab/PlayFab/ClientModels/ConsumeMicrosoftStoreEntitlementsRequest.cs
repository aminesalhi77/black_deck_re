namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ConsumeMicrosoftStoreEntitlementsRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public MicrosoftStorePayload MarketplaceSpecificData; //Field offset: 0x28

	public ConsumeMicrosoftStoreEntitlementsRequest() { }

}

