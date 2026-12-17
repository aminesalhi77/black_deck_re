namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class DeleteRemoteUserRequest : PlayFabRequestCommon
{
	public string BuildId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public string Region; //Field offset: 0x28
	public string Username; //Field offset: 0x30
	public string VmId; //Field offset: 0x38

	public DeleteRemoteUserRequest() { }

}

