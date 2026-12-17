namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class ApplyToGroupRequest : PlayFabRequestCommon
{
	public Nullable<Boolean> AutoAcceptOutstandingInvite; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public EntityKey Group; //Field offset: 0x30

	public ApplyToGroupRequest() { }

}

