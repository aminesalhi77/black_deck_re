namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class ChangeMemberRoleRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string DestinationRoleId; //Field offset: 0x20
	public EntityKey Group; //Field offset: 0x28
	public List<EntityKey> Members; //Field offset: 0x30
	public string OriginRoleId; //Field offset: 0x38

	public ChangeMemberRoleRequest() { }

}

