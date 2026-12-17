namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class GroupRole : PlayFabBaseModel
{
	public string RoleId; //Field offset: 0x10
	public string RoleName; //Field offset: 0x18

	public GroupRole() { }

}

