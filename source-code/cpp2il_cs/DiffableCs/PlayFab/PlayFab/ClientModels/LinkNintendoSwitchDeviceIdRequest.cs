namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LinkNintendoSwitchDeviceIdRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public Nullable<Boolean> ForceLink; //Field offset: 0x20
	public string NintendoSwitchDeviceId; //Field offset: 0x28

	public LinkNintendoSwitchDeviceIdRequest() { }

}

