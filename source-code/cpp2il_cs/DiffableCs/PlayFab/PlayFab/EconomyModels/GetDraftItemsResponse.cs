namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class GetDraftItemsResponse : PlayFabResultCommon
{
	public string ContinuationToken; //Field offset: 0x20
	public List<CatalogItem> Items; //Field offset: 0x28

	public GetDraftItemsResponse() { }

}

