namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class DeleteBuildAliasRequest : PlayFabRequestCommon
{
	public string AliasId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20

	public DeleteBuildAliasRequest() { }

}

