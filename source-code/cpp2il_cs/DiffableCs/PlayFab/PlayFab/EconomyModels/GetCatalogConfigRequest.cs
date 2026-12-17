namespace PlayFab.EconomyModels;

public class GetCatalogConfigRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public GetCatalogConfigRequest() { }

}

