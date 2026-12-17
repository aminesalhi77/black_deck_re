namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LinkAndroidDeviceIDRequest : PlayFabRequestCommon
{
	public string AndroidDevice; //Field offset: 0x18
	public string AndroidDeviceId; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public Nullable<Boolean> ForceLink; //Field offset: 0x30
	public string OS; //Field offset: 0x38

	public LinkAndroidDeviceIDRequest() { }

}

