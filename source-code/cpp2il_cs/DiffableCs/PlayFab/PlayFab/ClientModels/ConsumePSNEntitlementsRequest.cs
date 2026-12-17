namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ConsumePSNEntitlementsRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public int ServiceLabel; //Field offset: 0x28

	public ConsumePSNEntitlementsRequest() { }

}

