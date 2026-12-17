namespace PlayFab.ClientModels;

public class UserSettings : PlayFabBaseModel
{
	public bool GatherDeviceInfo; //Field offset: 0x10
	public bool GatherFocusInfo; //Field offset: 0x11
	public bool NeedsAttribution; //Field offset: 0x12

	public UserSettings() { }

}

