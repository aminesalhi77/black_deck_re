namespace PlayFab.ClientModels;

public class RemoveFriendRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public string FriendPlayFabId; //Field offset: 0x18

	public RemoveFriendRequest() { }

}

