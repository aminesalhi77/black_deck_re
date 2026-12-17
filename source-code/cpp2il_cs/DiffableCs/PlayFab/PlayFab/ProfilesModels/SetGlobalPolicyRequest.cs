namespace PlayFab.ProfilesModels;

[Nullable(0)]
[NullableContext(1)]
public class SetGlobalPolicyRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public List<EntityPermissionStatement> Permissions; //Field offset: 0x20

	public SetGlobalPolicyRequest() { }

}

