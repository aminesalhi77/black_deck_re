namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class GetItemReviewSummaryResponse : PlayFabResultCommon
{
	public Review LeastFavorableReview; //Field offset: 0x20
	public Review MostFavorableReview; //Field offset: 0x28
	public Rating Rating; //Field offset: 0x30
	public int ReviewsCount; //Field offset: 0x38

	public GetItemReviewSummaryResponse() { }

}

