namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ConsumeXboxEntitlementsRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public string XboxToken; //Field offset: 0x28

	public ConsumeXboxEntitlementsRequest() { }

}

