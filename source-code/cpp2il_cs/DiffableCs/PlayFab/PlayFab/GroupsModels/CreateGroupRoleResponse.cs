namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateGroupRoleResponse : PlayFabResultCommon
{
	public int ProfileVersion; //Field offset: 0x20
	public string RoleId; //Field offset: 0x28
	public string RoleName; //Field offset: 0x30

	public CreateGroupRoleResponse() { }

}

