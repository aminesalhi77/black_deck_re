namespace PlayFab.ProfilesModels;

public class SetEntityProfilePolicyResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<EntityPermissionStatement> Permissions; //Field offset: 0x20

	public SetEntityProfilePolicyResponse() { }

}

