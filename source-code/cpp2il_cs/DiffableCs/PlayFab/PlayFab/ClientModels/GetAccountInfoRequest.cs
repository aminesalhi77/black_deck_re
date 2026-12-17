namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetAccountInfoRequest : PlayFabRequestCommon
{
	public string Email; //Field offset: 0x18
	public string PlayFabId; //Field offset: 0x20
	public string TitleDisplayName; //Field offset: 0x28
	public string Username; //Field offset: 0x30

	public GetAccountInfoRequest() { }

}

