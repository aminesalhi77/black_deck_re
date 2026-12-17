namespace PlayFab.MultiplayerModels;

public class EnableMultiplayerServersForTitleRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public EnableMultiplayerServersForTitleRequest() { }

}

