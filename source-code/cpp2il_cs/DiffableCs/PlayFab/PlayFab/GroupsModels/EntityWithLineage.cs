namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class EntityWithLineage : PlayFabBaseModel
{
	public EntityKey Key; //Field offset: 0x10
	public Dictionary<String, EntityKey> Lineage; //Field offset: 0x18

	public EntityWithLineage() { }

}

