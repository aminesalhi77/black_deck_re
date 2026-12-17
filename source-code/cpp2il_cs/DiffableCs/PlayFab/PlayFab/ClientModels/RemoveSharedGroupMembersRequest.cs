namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class RemoveSharedGroupMembersRequest : PlayFabRequestCommon
{
	public List<String> PlayFabIds; //Field offset: 0x18
	public string SharedGroupId; //Field offset: 0x20

	public RemoveSharedGroupMembersRequest() { }

}

