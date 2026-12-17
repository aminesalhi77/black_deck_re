namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class SetFriendTagsRequest : PlayFabRequestCommon
{
	public string FriendPlayFabId; //Field offset: 0x18
	public List<String> Tags; //Field offset: 0x20

	public SetFriendTagsRequest() { }

}

