namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class UpdateGroupRequest : PlayFabRequestCommon
{
	public string AdminRoleId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public Nullable<Int32> ExpectedProfileVersion; //Field offset: 0x28
	public EntityKey Group; //Field offset: 0x30
	public string GroupName; //Field offset: 0x38
	public string MemberRoleId; //Field offset: 0x40

	public UpdateGroupRequest() { }

}

