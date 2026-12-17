namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class ListBuildAliasesResponse : PlayFabResultCommon
{
	public List<BuildAliasDetailsResponse> BuildAliases; //Field offset: 0x20
	public int PageSize; //Field offset: 0x28
	public string SkipToken; //Field offset: 0x30

	public ListBuildAliasesResponse() { }

}

