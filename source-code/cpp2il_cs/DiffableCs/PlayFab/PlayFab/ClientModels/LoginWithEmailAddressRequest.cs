namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LoginWithEmailAddressRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string Email; //Field offset: 0x20
	public GetPlayerCombinedInfoRequestParams InfoRequestParameters; //Field offset: 0x28
	public string Password; //Field offset: 0x30
	public string TitleId; //Field offset: 0x38

	public LoginWithEmailAddressRequest() { }

}

