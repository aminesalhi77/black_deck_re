namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class InviteToGroupRequest : PlayFabRequestCommon
{
	public Nullable<Boolean> AutoAcceptOutstandingApplication; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public EntityKey Group; //Field offset: 0x30
	public string RoleId; //Field offset: 0x38

	public InviteToGroupRequest() { }

}

