namespace PlayFab.ClientModels;

public class UnlinkFacebookAccountRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public UnlinkFacebookAccountRequest() { }

}

