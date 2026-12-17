namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetPlayerTagsResult : PlayFabResultCommon
{
	public string PlayFabId; //Field offset: 0x20
	public List<String> Tags; //Field offset: 0x28

	public GetPlayerTagsResult() { }

}

