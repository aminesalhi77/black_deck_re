namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class DeleteBuildRegionRequest : PlayFabRequestCommon
{
	public string BuildId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public string Region; //Field offset: 0x28

	public DeleteBuildRegionRequest() { }

}

