namespace PlayFab.ClientModels;

public class GetLeaderboardForUsersCharactersResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<CharacterLeaderboardEntry> Leaderboard; //Field offset: 0x20

	public GetLeaderboardForUsersCharactersResult() { }

}

