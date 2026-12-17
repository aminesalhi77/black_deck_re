namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetPlayerTagsRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string Namespace; //Field offset: 0x20
	public string PlayFabId; //Field offset: 0x28

	public GetPlayerTagsRequest() { }

}

