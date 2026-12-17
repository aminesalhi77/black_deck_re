namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class RegisterPlayFabUserResult : PlayFabLoginResultCommon
{
	public EntityTokenResponse EntityToken; //Field offset: 0x28
	public string PlayFabId; //Field offset: 0x30
	public string SessionTicket; //Field offset: 0x38
	public UserSettings SettingsForUser; //Field offset: 0x40
	public string Username; //Field offset: 0x48

	public RegisterPlayFabUserResult() { }

}

