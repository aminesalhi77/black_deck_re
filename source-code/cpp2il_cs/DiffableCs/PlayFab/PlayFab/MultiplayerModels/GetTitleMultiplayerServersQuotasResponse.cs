namespace PlayFab.MultiplayerModels;

public class GetTitleMultiplayerServersQuotasResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public TitleMultiplayerServersQuotas Quotas; //Field offset: 0x20

	public GetTitleMultiplayerServersQuotasResponse() { }

}

