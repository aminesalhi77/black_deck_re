namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateRemoteUserRequest : PlayFabRequestCommon
{
	public string BuildId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public Nullable<DateTime> ExpirationTime; //Field offset: 0x28
	public string Region; //Field offset: 0x38
	public string Username; //Field offset: 0x40
	public string VmId; //Field offset: 0x48

	public CreateRemoteUserRequest() { }

}

