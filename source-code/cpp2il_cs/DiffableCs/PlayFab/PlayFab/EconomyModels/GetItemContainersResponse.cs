namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class GetItemContainersResponse : PlayFabResultCommon
{
	public List<CatalogItem> Containers; //Field offset: 0x20
	public string ContinuationToken; //Field offset: 0x28

	public GetItemContainersResponse() { }

}

