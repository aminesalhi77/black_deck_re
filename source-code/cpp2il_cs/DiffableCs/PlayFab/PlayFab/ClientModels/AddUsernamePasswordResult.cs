namespace PlayFab.ClientModels;

public class AddUsernamePasswordResult : PlayFabResultCommon
{
	[Nullable(1)]
	public string Username; //Field offset: 0x20

	public AddUsernamePasswordResult() { }

}

