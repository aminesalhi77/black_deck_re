namespace PlayFab.EconomyModels;

public class GetItemsResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<CatalogItem> Items; //Field offset: 0x20

	public GetItemsResponse() { }

}

