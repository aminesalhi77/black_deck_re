namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class GroupInvitation : PlayFabBaseModel
{
	public DateTime Expires; //Field offset: 0x10
	public EntityKey Group; //Field offset: 0x18
	public EntityWithLineage InvitedByEntity; //Field offset: 0x20
	public EntityWithLineage InvitedEntity; //Field offset: 0x28
	public string RoleId; //Field offset: 0x30

	public GroupInvitation() { }

}

