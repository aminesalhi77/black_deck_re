namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class RefreshPSNAuthTokenRequest : PlayFabRequestCommon
{
	public string AuthCode; //Field offset: 0x18
	public Nullable<Int32> IssuerId; //Field offset: 0x20
	public string RedirectUri; //Field offset: 0x28

	public RefreshPSNAuthTokenRequest() { }

}

