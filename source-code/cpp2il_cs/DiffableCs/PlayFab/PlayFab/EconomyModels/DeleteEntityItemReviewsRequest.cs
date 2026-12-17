namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class DeleteEntityItemReviewsRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20

	public DeleteEntityItemReviewsRequest() { }

}

