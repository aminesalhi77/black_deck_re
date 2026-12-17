namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class AndroidDevicePushNotificationRegistrationRequest : PlayFabRequestCommon
{
	public string ConfirmationMessage; //Field offset: 0x18
	public string DeviceToken; //Field offset: 0x20
	public Nullable<Boolean> SendPushNotificationConfirmation; //Field offset: 0x28

	public AndroidDevicePushNotificationRegistrationRequest() { }

}

