namespace PlayFab.ClientModels;

public class GetCatalogItemsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<CatalogItem> Catalog; //Field offset: 0x20

	public GetCatalogItemsResult() { }

}

