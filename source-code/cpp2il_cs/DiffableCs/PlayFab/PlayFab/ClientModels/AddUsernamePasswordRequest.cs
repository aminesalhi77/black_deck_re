namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class AddUsernamePasswordRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string Email; //Field offset: 0x20
	public string Password; //Field offset: 0x28
	public string Username; //Field offset: 0x30

	public AddUsernamePasswordRequest() { }

}

