namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class AddFriendRequest : PlayFabRequestCommon
{
	public string FriendEmail; //Field offset: 0x18
	public string FriendPlayFabId; //Field offset: 0x20
	public string FriendTitleDisplayName; //Field offset: 0x28
	public string FriendUsername; //Field offset: 0x30

	public AddFriendRequest() { }

}

