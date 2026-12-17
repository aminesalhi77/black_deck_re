namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class FindLobbiesResult : PlayFabResultCommon
{
	public List<LobbySummary> Lobbies; //Field offset: 0x20
	public PaginationResponse Pagination; //Field offset: 0x28

	public FindLobbiesResult() { }

}

