namespace PlayFab.ClientModels;

public class GetFriendsListResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<FriendInfo> Friends; //Field offset: 0x20

	public GetFriendsListResult() { }

}

