namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UnlinkAndroidDeviceIDRequest : PlayFabRequestCommon
{
	public string AndroidDeviceId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20

	public UnlinkAndroidDeviceIDRequest() { }

}

