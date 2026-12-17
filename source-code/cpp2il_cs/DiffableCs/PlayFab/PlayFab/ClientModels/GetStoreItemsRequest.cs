namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetStoreItemsRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public string StoreId; //Field offset: 0x20

	public GetStoreItemsRequest() { }

}

