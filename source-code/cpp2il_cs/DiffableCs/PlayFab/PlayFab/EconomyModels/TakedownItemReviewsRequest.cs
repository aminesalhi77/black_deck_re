namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class TakedownItemReviewsRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public List<ReviewTakedown> Reviews; //Field offset: 0x20

	public TakedownItemReviewsRequest() { }

}

