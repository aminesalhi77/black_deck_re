namespace PlayFab.ClientModels;

public class UnlinkKongregateAccountRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public UnlinkKongregateAccountRequest() { }

}

