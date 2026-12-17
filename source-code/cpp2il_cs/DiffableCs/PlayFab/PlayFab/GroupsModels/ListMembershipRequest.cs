namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class ListMembershipRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20

	public ListMembershipRequest() { }

}

