namespace PlayFab.ClientModels;

public class UserCustomIdInfo : PlayFabBaseModel
{
	[Nullable(1)]
	public string CustomId; //Field offset: 0x10

	public UserCustomIdInfo() { }

}

