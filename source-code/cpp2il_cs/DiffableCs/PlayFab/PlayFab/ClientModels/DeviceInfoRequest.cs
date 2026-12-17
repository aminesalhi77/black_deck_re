namespace PlayFab.ClientModels;

public class DeviceInfoRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, Object> Info; //Field offset: 0x18

	public DeviceInfoRequest() { }

}

