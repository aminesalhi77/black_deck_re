namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class GetItemReviewsRequest : PlayFabRequestCommon
{
	public CatalogAlternateId AlternateId; //Field offset: 0x18
	public string ContinuationToken; //Field offset: 0x20
	public int Count; //Field offset: 0x28
	public Dictionary<String, String> CustomTags; //Field offset: 0x30
	public string Id; //Field offset: 0x38
	public string OrderBy; //Field offset: 0x40

	public GetItemReviewsRequest() { }

}

