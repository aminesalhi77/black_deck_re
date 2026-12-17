namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateRemoteUserResponse : PlayFabResultCommon
{
	public Nullable<DateTime> ExpirationTime; //Field offset: 0x20
	public string Password; //Field offset: 0x30
	public string Username; //Field offset: 0x38

	public CreateRemoteUserResponse() { }

}

