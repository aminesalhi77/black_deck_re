namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class InviteToGroupResponse : PlayFabResultCommon
{
	public DateTime Expires; //Field offset: 0x20
	public EntityKey Group; //Field offset: 0x28
	public EntityWithLineage InvitedByEntity; //Field offset: 0x30
	public EntityWithLineage InvitedEntity; //Field offset: 0x38
	public string RoleId; //Field offset: 0x40

	public InviteToGroupResponse() { }

}

