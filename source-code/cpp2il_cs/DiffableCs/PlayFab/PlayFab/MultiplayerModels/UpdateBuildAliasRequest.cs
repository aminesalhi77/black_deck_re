namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class UpdateBuildAliasRequest : PlayFabRequestCommon
{
	public string AliasId; //Field offset: 0x18
	public string AliasName; //Field offset: 0x20
	public List<BuildSelectionCriterion> BuildSelectionCriteria; //Field offset: 0x28
	public Dictionary<String, String> CustomTags; //Field offset: 0x30

	public UpdateBuildAliasRequest() { }

}

