namespace PlayFab.ClientModels;

public class UserAppleIdInfo : PlayFabBaseModel
{
	[Nullable(1)]
	public string AppleSubjectId; //Field offset: 0x10

	public UserAppleIdInfo() { }

}

