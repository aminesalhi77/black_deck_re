namespace PlayFab.ClientModels;

public class UnlinkGameCenterAccountRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public UnlinkGameCenterAccountRequest() { }

}

