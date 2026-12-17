namespace PlayFab.MultiplayerModels;

public class GetTitleEnabledForMultiplayerServersStatusRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public GetTitleEnabledForMultiplayerServersStatusRequest() { }

}

