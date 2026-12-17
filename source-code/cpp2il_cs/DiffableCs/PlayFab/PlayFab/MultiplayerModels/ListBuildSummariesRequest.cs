namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class ListBuildSummariesRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public Nullable<Int32> PageSize; //Field offset: 0x20
	public string SkipToken; //Field offset: 0x28

	public ListBuildSummariesRequest() { }

}

