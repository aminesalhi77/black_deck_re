namespace PlayFab.AuthenticationModels;

[Nullable(0)]
[NullableContext(1)]
public class AuthenticateCustomIdRequest : PlayFabRequestCommon
{
	public string CustomId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20

	public AuthenticateCustomIdRequest() { }

}

