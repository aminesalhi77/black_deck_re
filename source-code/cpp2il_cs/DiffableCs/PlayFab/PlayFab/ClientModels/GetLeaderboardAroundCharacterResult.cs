namespace PlayFab.ClientModels;

public class GetLeaderboardAroundCharacterResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<CharacterLeaderboardEntry> Leaderboard; //Field offset: 0x20

	public GetLeaderboardAroundCharacterResult() { }

}

