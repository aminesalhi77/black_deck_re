namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class GroupWithRoles : PlayFabBaseModel
{
	public EntityKey Group; //Field offset: 0x10
	public string GroupName; //Field offset: 0x18
	public int ProfileVersion; //Field offset: 0x20
	public List<GroupRole> Roles; //Field offset: 0x28

	public GroupWithRoles() { }

}

