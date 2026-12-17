namespace PlayFab.ClientModels;

public class GetPublisherDataRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public List<String> Keys; //Field offset: 0x18

	public GetPublisherDataRequest() { }

}

