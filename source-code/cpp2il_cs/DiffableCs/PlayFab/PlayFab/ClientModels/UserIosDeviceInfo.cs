namespace PlayFab.ClientModels;

public class UserIosDeviceInfo : PlayFabBaseModel
{
	[Nullable(1)]
	public string IosDeviceId; //Field offset: 0x10

	public UserIosDeviceInfo() { }

}

