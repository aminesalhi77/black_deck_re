namespace PlayFab.ClientModels;

public class UnlinkPSNAccountRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public UnlinkPSNAccountRequest() { }

}

