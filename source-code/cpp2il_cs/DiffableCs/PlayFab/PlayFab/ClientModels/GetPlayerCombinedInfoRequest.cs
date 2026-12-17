namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetPlayerCombinedInfoRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public GetPlayerCombinedInfoRequestParams InfoRequestParameters; //Field offset: 0x20
	public string PlayFabId; //Field offset: 0x28

	public GetPlayerCombinedInfoRequest() { }

}

