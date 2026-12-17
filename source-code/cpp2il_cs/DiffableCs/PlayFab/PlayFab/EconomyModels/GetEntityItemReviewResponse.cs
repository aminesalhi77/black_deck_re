namespace PlayFab.EconomyModels;

public class GetEntityItemReviewResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public Review Review; //Field offset: 0x20

	public GetEntityItemReviewResponse() { }

}

