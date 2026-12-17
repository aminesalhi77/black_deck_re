namespace PlayFab.ClientModels;

public class GetPublisherDataResult : PlayFabResultCommon
{
	[Nullable(1)]
	public Dictionary<String, String> Data; //Field offset: 0x20

	public GetPublisherDataResult() { }

}

