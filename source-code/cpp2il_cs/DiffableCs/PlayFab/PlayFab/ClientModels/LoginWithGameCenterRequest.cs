namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LoginWithGameCenterRequest : PlayFabRequestCommon
{
	public Nullable<Boolean> CreateAccount; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public string EncryptedRequest; //Field offset: 0x28
	public GetPlayerCombinedInfoRequestParams InfoRequestParameters; //Field offset: 0x30
	public string PlayerId; //Field offset: 0x38
	public string PlayerSecret; //Field offset: 0x40
	public string PublicKeyUrl; //Field offset: 0x48
	public string Salt; //Field offset: 0x50
	public string Signature; //Field offset: 0x58
	public string Timestamp; //Field offset: 0x60
	public string TitleId; //Field offset: 0x68

	public LoginWithGameCenterRequest() { }

}

