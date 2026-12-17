namespace PlayFab.MultiplayerModels;

public class ListMatchmakingQueuesResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<MatchmakingQueueConfig> MatchMakingQueues; //Field offset: 0x20

	public ListMatchmakingQueuesResult() { }

}

