namespace PlayFab.MultiplayerModels;

public class ListMatchmakingQueuesRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public ListMatchmakingQueuesRequest() { }

}

