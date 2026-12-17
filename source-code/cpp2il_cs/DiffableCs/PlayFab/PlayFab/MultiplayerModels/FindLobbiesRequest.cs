namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class FindLobbiesRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string Filter; //Field offset: 0x20
	public string OrderBy; //Field offset: 0x28
	public PaginationRequest Pagination; //Field offset: 0x30

	public FindLobbiesRequest() { }

}

