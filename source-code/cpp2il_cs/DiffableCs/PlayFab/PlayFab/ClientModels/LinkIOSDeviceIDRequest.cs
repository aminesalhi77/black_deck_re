namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LinkIOSDeviceIDRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string DeviceId; //Field offset: 0x20
	public string DeviceModel; //Field offset: 0x28
	public Nullable<Boolean> ForceLink; //Field offset: 0x30
	public string OS; //Field offset: 0x38

	public LinkIOSDeviceIDRequest() { }

}

