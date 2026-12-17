namespace PlayFab.CloudScriptModels;

public class PushNotificationRegistrationModel : PlayFabBaseModel
{
	[Nullable(1)]
	public string NotificationEndpointARN; //Field offset: 0x10
	public Nullable<PushNotificationPlatform> Platform; //Field offset: 0x18

	public PushNotificationRegistrationModel() { }

}

