namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class UpdateGroupRoleRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public Nullable<Int32> ExpectedProfileVersion; //Field offset: 0x20
	public EntityKey Group; //Field offset: 0x28
	public string RoleId; //Field offset: 0x30
	public string RoleName; //Field offset: 0x38

	public UpdateGroupRoleRequest() { }

}

