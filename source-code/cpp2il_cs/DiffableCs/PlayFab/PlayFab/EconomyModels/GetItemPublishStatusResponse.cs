namespace PlayFab.EconomyModels;

public class GetItemPublishStatusResponse : PlayFabResultCommon
{
	public Nullable<PublishResult> Result; //Field offset: 0x20
	[Nullable(1)]
	public string StatusMessage; //Field offset: 0x28

	public GetItemPublishStatusResponse() { }

}

