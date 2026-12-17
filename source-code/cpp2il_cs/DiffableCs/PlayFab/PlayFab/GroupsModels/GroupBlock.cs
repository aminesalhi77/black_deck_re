namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class GroupBlock : PlayFabBaseModel
{
	public EntityWithLineage Entity; //Field offset: 0x10
	public EntityKey Group; //Field offset: 0x18

	public GroupBlock() { }

}

