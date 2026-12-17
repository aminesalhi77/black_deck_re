namespace PlayFab.ClientModels;

public class GetCatalogItemsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public string CatalogVersion; //Field offset: 0x18

	public GetCatalogItemsRequest() { }

}

