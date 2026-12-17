namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class DeleteContainerImageRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string ImageName; //Field offset: 0x20

	public DeleteContainerImageRequest() { }

}

