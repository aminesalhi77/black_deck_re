namespace PlayFab.MultiplayerModels;

public class CreateTitleMultiplayerServersQuotaChangeResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public string RequestId; //Field offset: 0x20
	public bool WasApproved; //Field offset: 0x28

	public CreateTitleMultiplayerServersQuotaChangeResponse() { }

}

