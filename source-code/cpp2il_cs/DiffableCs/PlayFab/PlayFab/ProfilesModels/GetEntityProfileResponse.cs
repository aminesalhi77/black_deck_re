namespace PlayFab.ProfilesModels;

public class GetEntityProfileResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public EntityProfileBody Profile; //Field offset: 0x20

	public GetEntityProfileResponse() { }

}

