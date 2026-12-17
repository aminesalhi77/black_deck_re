namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateBuildAliasRequest : PlayFabRequestCommon
{
	public string AliasName; //Field offset: 0x18
	public List<BuildSelectionCriterion> BuildSelectionCriteria; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28

	public CreateBuildAliasRequest() { }

}

