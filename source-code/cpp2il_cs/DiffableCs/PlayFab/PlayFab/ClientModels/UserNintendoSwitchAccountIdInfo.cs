namespace PlayFab.ClientModels;

public class UserNintendoSwitchAccountIdInfo : PlayFabBaseModel
{
	[Nullable(1)]
	public string NintendoSwitchAccountSubjectId; //Field offset: 0x10

	public UserNintendoSwitchAccountIdInfo() { }

}

