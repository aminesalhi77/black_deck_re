namespace PlayFab.MultiplayerModels;

public class GetQueueStatisticsResult : PlayFabResultCommon
{
	public Nullable<UInt32> NumberOfPlayersMatching; //Field offset: 0x20
	[Nullable(1)]
	public Statistics TimeToMatchStatisticsInSeconds; //Field offset: 0x28

	public GetQueueStatisticsResult() { }

}

