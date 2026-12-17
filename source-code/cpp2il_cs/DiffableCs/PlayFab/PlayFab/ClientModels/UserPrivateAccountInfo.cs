namespace PlayFab.ClientModels;

public class UserPrivateAccountInfo : PlayFabBaseModel
{
	[Nullable(1)]
	public string Email; //Field offset: 0x10

	public UserPrivateAccountInfo() { }

}

