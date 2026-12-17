namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LoginResult : PlayFabLoginResultCommon
{
	public EntityTokenResponse EntityToken; //Field offset: 0x28
	public GetPlayerCombinedInfoResultPayload InfoResultPayload; //Field offset: 0x30
	public Nullable<DateTime> LastLoginTime; //Field offset: 0x38
	public bool NewlyCreated; //Field offset: 0x48
	public string PlayFabId; //Field offset: 0x50
	public string SessionTicket; //Field offset: 0x58
	public UserSettings SettingsForUser; //Field offset: 0x60
	public TreatmentAssignment TreatmentAssignment; //Field offset: 0x68

	public LoginResult() { }

}

