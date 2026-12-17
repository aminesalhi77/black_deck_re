namespace PlayFab.ClientModels;

public class GetFriendLeaderboardAroundPlayerResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<PlayerLeaderboardEntry> Leaderboard; //Field offset: 0x20
	public Nullable<DateTime> NextReset; //Field offset: 0x28
	public int Version; //Field offset: 0x38

	public GetFriendLeaderboardAroundPlayerResult() { }

}

