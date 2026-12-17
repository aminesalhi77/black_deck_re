namespace PlayFab.AuthenticationModels;

[Nullable(0)]
[NullableContext(1)]
public class ValidateEntityTokenRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string EntityToken; //Field offset: 0x20

	public ValidateEntityTokenRequest() { }

}

