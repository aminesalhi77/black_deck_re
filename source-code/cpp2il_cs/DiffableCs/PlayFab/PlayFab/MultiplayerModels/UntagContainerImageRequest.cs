namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class UntagContainerImageRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string ImageName; //Field offset: 0x20
	public string Tag; //Field offset: 0x28

	public UntagContainerImageRequest() { }

}

