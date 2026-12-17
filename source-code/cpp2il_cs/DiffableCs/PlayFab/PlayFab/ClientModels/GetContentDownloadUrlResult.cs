namespace PlayFab.ClientModels;

public class GetContentDownloadUrlResult : PlayFabResultCommon
{
	[Nullable(1)]
	public string URL; //Field offset: 0x20

	public GetContentDownloadUrlResult() { }

}

