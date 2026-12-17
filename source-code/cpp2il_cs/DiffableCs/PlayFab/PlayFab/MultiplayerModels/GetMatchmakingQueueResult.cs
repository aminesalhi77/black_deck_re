namespace PlayFab.MultiplayerModels;

public class GetMatchmakingQueueResult : PlayFabResultCommon
{
	[Nullable(1)]
	public MatchmakingQueueConfig MatchmakingQueue; //Field offset: 0x20

	public GetMatchmakingQueueResult() { }

}

