namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class UpdateBuildNameRequest : PlayFabRequestCommon
{
	public string BuildId; //Field offset: 0x18
	public string BuildName; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28

	public UpdateBuildNameRequest() { }

}

