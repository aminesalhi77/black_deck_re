namespace PlayFab.ProfilesModels;

[Nullable(0)]
[NullableContext(1)]
public class SetEntityProfilePolicyRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public List<EntityPermissionStatement> Statements; //Field offset: 0x28

	public SetEntityProfilePolicyRequest() { }

}

