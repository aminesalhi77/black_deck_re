namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LoginWithKongregateRequest : PlayFabRequestCommon
{
	public string AuthTicket; //Field offset: 0x18
	public Nullable<Boolean> CreateAccount; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public string EncryptedRequest; //Field offset: 0x30
	public GetPlayerCombinedInfoRequestParams InfoRequestParameters; //Field offset: 0x38
	public string KongregateId; //Field offset: 0x40
	public string PlayerSecret; //Field offset: 0x48
	public string TitleId; //Field offset: 0x50

	public LoginWithKongregateRequest() { }

}

