namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class SetMatchmakingQueueRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public MatchmakingQueueConfig MatchmakingQueue; //Field offset: 0x20

	public SetMatchmakingQueueRequest() { }

}

