namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateGroupResponse : PlayFabResultCommon
{
	public string AdminRoleId; //Field offset: 0x20
	public DateTime Created; //Field offset: 0x28
	public EntityKey Group; //Field offset: 0x30
	public string GroupName; //Field offset: 0x38
	public string MemberRoleId; //Field offset: 0x40
	public int ProfileVersion; //Field offset: 0x48
	public Dictionary<String, String> Roles; //Field offset: 0x50

	public CreateGroupResponse() { }

}

