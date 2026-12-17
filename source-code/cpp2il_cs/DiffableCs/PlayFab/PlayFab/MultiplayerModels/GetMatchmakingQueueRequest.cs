namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class GetMatchmakingQueueRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string QueueName; //Field offset: 0x20

	public GetMatchmakingQueueRequest() { }

}

