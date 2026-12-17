namespace PlayFab.ClientModels;

public class GetPlayerProfileResult : PlayFabResultCommon
{
	[Nullable(1)]
	public PlayerProfileModel PlayerProfile; //Field offset: 0x20

	public GetPlayerProfileResult() { }

}

