namespace PlayFab.ClientModels;

public class UserGameCenterInfo : PlayFabBaseModel
{
	[Nullable(1)]
	public string GameCenterId; //Field offset: 0x10

	public UserGameCenterInfo() { }

}

