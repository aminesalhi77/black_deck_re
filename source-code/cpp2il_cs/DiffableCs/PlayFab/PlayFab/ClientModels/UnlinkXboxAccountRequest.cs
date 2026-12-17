namespace PlayFab.ClientModels;

public class UnlinkXboxAccountRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public UnlinkXboxAccountRequest() { }

}

