namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetPlayerCombinedInfoResult : PlayFabResultCommon
{
	public GetPlayerCombinedInfoResultPayload InfoResultPayload; //Field offset: 0x20
	public string PlayFabId; //Field offset: 0x28

	public GetPlayerCombinedInfoResult() { }

}

