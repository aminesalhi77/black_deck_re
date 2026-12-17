namespace PlayFab.ProfilesModels;

public class GetEntityProfilesResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<EntityProfileBody> Profiles; //Field offset: 0x20

	public GetEntityProfilesResponse() { }

}

