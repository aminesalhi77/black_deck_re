namespace PlayFab.ClientModels;

public class GetPlayerSegmentsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<GetSegmentResult> Segments; //Field offset: 0x20

	public GetPlayerSegmentsResult() { }

}

