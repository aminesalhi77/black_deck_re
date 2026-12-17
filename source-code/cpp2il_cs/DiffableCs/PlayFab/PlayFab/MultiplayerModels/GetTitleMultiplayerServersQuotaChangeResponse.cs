namespace PlayFab.MultiplayerModels;

public class GetTitleMultiplayerServersQuotaChangeResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public QuotaChange Change; //Field offset: 0x20

	public GetTitleMultiplayerServersQuotaChangeResponse() { }

}

