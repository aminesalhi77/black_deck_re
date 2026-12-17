namespace PlayFab.MultiplayerModels;

public class GetMultiplayerServerLogsResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public string LogDownloadUrl; //Field offset: 0x20

	public GetMultiplayerServerLogsResponse() { }

}

