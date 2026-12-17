namespace PlayFab.MultiplayerModels;

public class ListTitleMultiplayerServersQuotaChangesResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<QuotaChange> Changes; //Field offset: 0x20

	public ListTitleMultiplayerServersQuotaChangesResponse() { }

}

