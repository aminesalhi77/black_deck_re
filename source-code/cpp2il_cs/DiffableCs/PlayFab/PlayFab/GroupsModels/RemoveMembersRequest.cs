namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class RemoveMembersRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Group; //Field offset: 0x20
	public List<EntityKey> Members; //Field offset: 0x28
	public string RoleId; //Field offset: 0x30

	public RemoveMembersRequest() { }

}

