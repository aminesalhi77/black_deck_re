namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class EntityMemberRole : PlayFabBaseModel
{
	public List<EntityWithLineage> Members; //Field offset: 0x10
	public string RoleId; //Field offset: 0x18
	public string RoleName; //Field offset: 0x20

	public EntityMemberRole() { }

}

