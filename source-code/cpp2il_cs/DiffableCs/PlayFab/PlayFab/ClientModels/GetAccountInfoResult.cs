namespace PlayFab.ClientModels;

public class GetAccountInfoResult : PlayFabResultCommon
{
	[Nullable(1)]
	public UserAccountInfo AccountInfo; //Field offset: 0x20

	public GetAccountInfoResult() { }

}

